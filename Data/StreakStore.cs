using Microsoft.JSInterop;

namespace SocialStreakReminder.Data;

public sealed class StreakStore(
    IAuthService auth,
    IStreakRepository repository,
    IJSRuntime js,
    TimeProvider clock)
{
    private readonly SemaphoreSlim _writes = new(1, 1);
    private AuthSession? _session;

    public AppState State { get; private set; } = new();
    public DateTimeOffset Now => clock.GetUtcNow();
    public bool Ready { get; private set; }
    public bool IsSignedIn => _session is not null;
    public bool HasRecoveryToken => auth.HasRecoveryToken;
    public bool LoadFailed { get; private set; }
    public event Action? Changed;

    public void SetRecoveryToken(string accessToken) => auth.SetRecoveryToken(accessToken);

    public IReadOnlyList<Streak> Lineup => State.Streaks
        .OrderBy(x => Status(x) == StreakStatus.Done)
        .ThenBy(x => x.DeadlineUtc)
        .ToArray();

    public IReadOnlyList<ReminderEntry> Alerts
    {
        get
        {
            var now = Now;
            return Lineup.Where(streak => Status(streak) is StreakStatus.OnTrack or StreakStatus.DueSoon or StreakStatus.Urgent)
                .Select(streak =>
                {
                    var (tier, minutes) = Status(streak) switch
                    {
                        StreakStatus.Urgent => (ReminderTier.Urgent, State.Preferences.UrgentMinutes),
                        StreakStatus.DueSoon => (ReminderTier.DueSoon, State.Preferences.DueSoonMinutes),
                        _ => (ReminderTier.Early, State.Preferences.EarlyMinutes)
                    };
                    return new ReminderEntry(streak, tier, streak.DeadlineUtc - now, streak.DeadlineUtc.AddMinutes(-minutes));
                })
                .ToArray();
        }
    }

    public StreakStatus Status(Streak streak) => StreakRules.Status(streak, State, Now);

    public string Countdown(Streak streak) => Status(streak) switch
    {
        StreakStatus.Done => "Checked in today",
        StreakStatus.Expired => "Window closed",
        StreakStatus.Frozen => "Streak frozen",
        _ => $"{StreakRules.Countdown(streak.DeadlineUtc - Now)} left"
    };

    public async Task InitializeAsync(bool retry = false)
    {
        if (Ready && !retry) return;

        try
        {
            var session = await auth.GetSessionAsync();
            if (session is not null)
            {
                _session = session;
                State = HydrateSessionFields(await repository.LoadStateAsync(session.UserId), session);
            }
            else
            {
                _session = null;
                State = new();
            }
            LoadFailed = false;
        }
        catch
        {
            LoadFailed = true;
        }

        Ready = true;
        Changed?.Invoke();
    }

    public async Task<AuthResult> SignInAsync(string email, string password)
    {
        try
        {
            var result = await auth.SignInAsync(email, password);
            if (!result.Succeeded || result.Session is not { } session) return result;

            var loaded = HydrateSessionFields(await repository.LoadStateAsync(session.UserId), session);
            _session = session;
            State = loaded;
            LoadFailed = false;
            Ready = true;
            Changed?.Invoke();
            return result;
        }
        catch (Exception ex)
        {
            return AuthResult.Fail(ex.Message);
        }
    }

    public async Task<AuthResult> SignUpAsync(string name, string email, string password)
    {
        try
        {
            var result = await auth.SignUpAsync(name, email, password);
            if (!result.Succeeded) return result;

            if (result.Session is { } session)
            {
                var loaded = HydrateSessionFields(await repository.LoadStateAsync(session.UserId), session);
                _session = session;
                State = loaded;
                LoadFailed = false;
                Ready = true;
                Changed?.Invoke();
            }
            return result;
        }
        catch (Exception ex)
        {
            return AuthResult.Fail(ex.Message);
        }
    }

    public async Task<AuthResult> CompleteSessionAsync(string accessToken, string? refreshToken, int expiresIn)
    {
        try
        {
            var result = await auth.CompleteSessionAsync(accessToken, refreshToken, expiresIn);
            if (!result.Succeeded || result.Session is not { } session) return result;

            var loaded = HydrateSessionFields(await repository.LoadStateAsync(session.UserId), session);
            _session = session;
            State = loaded;
            LoadFailed = false;
            Ready = true;
            Changed?.Invoke();
            return result;
        }
        catch (Exception ex)
        {
            return AuthResult.Fail(ex.Message);
        }
    }

    public Task<OperationResult> ResendVerificationAsync(string email) =>
        auth.ResendVerificationAsync(email);

    public Task<OperationResult> SendPasswordResetAsync(string email) =>
        auth.SendPasswordResetAsync(email);

    public Task<OperationResult> UpdatePasswordAsync(string token, string newPassword) =>
        auth.UpdatePasswordAsync(token, newPassword);

    public async Task SignOutAsync()
    {
        await auth.SignOutAsync();
        _session = null;
        State = new();
        LoadFailed = false;
        Changed?.Invoke();
    }

    public Task<OperationResult> SavePreferencesAsync(ReminderPreferences preferences) =>
        ExecuteWriteAsync(async session =>
        {
            var result = await repository.SavePreferencesAsync(session.UserId, preferences);
            if (!result.Succeeded) return result;

            State.Preferences = preferences;
            return OperationResult.Ok();
        });

    public Task<OperationResult> SaveProfileAsync(string name, string email) =>
        ExecuteWriteAsync(async session =>
        {
            var cleanName = name.Trim();
            var cleanEmail = email.Trim();
            if (cleanName.Length == 0 || cleanEmail.Length == 0)
                return OperationResult.Fail("Enter your name and email address.");

            var result = await repository.SaveProfileAsync(session.UserId, cleanName, cleanEmail);
            if (!result.Succeeded) return result;

            State.ProfileName = cleanName;
            State.Email = cleanEmail;
            _session = session with { ProfileName = cleanName, Email = cleanEmail };
            return OperationResult.Ok();
        });

    public Task<OperationResult> SaveTimeZoneAsync(string zone) =>
        ExecuteWriteAsync(async session =>
        {
            if (!StreakRules.TimeZones.Contains(zone))
                return OperationResult.Fail("Select a valid time zone.");

            var now = Now;
            var oldZone = State.TimeZoneId;
            var replacements = new Dictionary<int, Streak>();
            for (var i = 0; i < State.Streaks.Count; i++)
            {
                var streak = State.Streaks[i];
                if (streak.Rule != ResetRule.Midnight || streak.DeadlineUtc <= now || streak.FrozenUntilUtc > now) continue;
                var checkedIn = StreakRules.CheckedInToday(streak, now, oldZone) && StreakRules.CheckedInToday(streak, now, zone);
                var deadline = checkedIn ? StreakRules.DeadlineAfterCheckIn(streak.Rule, now, zone) : StreakRules.NextMidnight(now, zone);
                replacements[i] = streak with { DeadlineUtc = deadline };
            }

            var result = await repository.SaveTimeZoneAsync(session.UserId, zone, replacements.Values.ToArray());
            if (!result.Succeeded) return result;

            State.TimeZoneId = zone;
            foreach (var (index, updated) in replacements)
                State.Streaks[index] = updated;
            return OperationResult.Ok();
        });

    public Task<OperationResult> SaveStreakAsync(Streak input) =>
        ExecuteWriteAsync(async session =>
        {
            if (string.IsNullOrWhiteSpace(input.Name) || input.Count < 0 || !StreakRules.Platforms.Contains(input.Platform))
                return OperationResult.Fail("Check the streak details and try again.");

            var now = Now;
            var index = State.Streaks.FindIndex(x => x.Id == input.Id);
            var isNew = index < 0;
            Streak updated;

            if (isNew)
            {
                updated = input with
                {
                    UserId = session.UserId,
                    Name = input.Name.Trim(),
                    DeadlineUtc = StreakRules.Deadline(input.Rule, now, State.TimeZoneId)
                };
            }
            else
            {
                var existing = State.Streaks[index];
                var deadline = existing.DeadlineUtc;
                if (existing.Rule != input.Rule && existing.DeadlineUtc > now && !(existing.FrozenUntilUtc > now))
                {
                    deadline = StreakRules.CheckedInToday(existing, now, State.TimeZoneId)
                        ? StreakRules.DeadlineAfterCheckIn(input.Rule, existing.LastCheckInUtc!.Value, State.TimeZoneId)
                        : StreakRules.Deadline(input.Rule, now, State.TimeZoneId);
                }

                updated = existing with
                {
                    UserId = session.UserId,
                    Name = input.Name.Trim(),
                    Platform = input.Platform,
                    Count = input.Count,
                    Rule = input.Rule,
                    DeadlineUtc = deadline
                };
            }

            var result = await repository.SaveStreakAsync(session.UserId, updated, isNew);
            if (!result.Succeeded) return result;

            if (isNew) State.Streaks.Add(updated);
            else State.Streaks[index] = updated;
            return OperationResult.Ok();
        });

    public Task<OperationResult> DeleteStreakAsync(string id) =>
        ExecuteWriteAsync(async session =>
        {
            var index = State.Streaks.FindIndex(x => x.Id == id);
            if (index < 0) return OperationResult.Fail("Streak could not be found.");

            var result = await repository.DeleteStreakAsync(session.UserId, id);
            if (!result.Succeeded) return result;

            State.Streaks.RemoveAt(index);
            State.CheckIns.RemoveAll(x => x.StreakId == id);
            State.Recovery.RemoveAll(x => x.StreakId == id);
            return OperationResult.Ok();
        });

    public Task<OperationResult> CheckInAsync(string id) =>
        ExecuteWriteAsync(async session =>
        {
            var index = State.Streaks.FindIndex(x => x.Id == id);
            if (index < 0) return OperationResult.Fail("Streak could not be found.");

            var streak = State.Streaks[index];
            var now = Now;
            if (streak.DeadlineUtc <= now || streak.Count == int.MaxValue || StreakRules.CheckedInToday(streak, now, State.TimeZoneId))
                return OperationResult.Fail("This streak is already checked in or its window has closed.");

            var count = streak.Count + 1;
            var updatedStreak = streak with
            {
                Count = count,
                LastCheckInUtc = now,
                FrozenUntilUtc = null,
                DeadlineUtc = StreakRules.DeadlineAfterCheckIn(streak.Rule, now, State.TimeZoneId)
            };
            var checkIn = new CheckIn(
                Guid.NewGuid().ToString("N"),
                id,
                now,
                count,
                PreviousCount: streak.Count,
                PreviousDeadlineUtc: streak.DeadlineUtc,
                PreviousLastCheckInUtc: streak.LastCheckInUtc,
                PreviousFrozenUntilUtc: streak.FrozenUntilUtc,
                PreviousRule: streak.Rule);

            var result = await repository.RecordCheckInAsync(session.UserId, updatedStreak, checkIn);
            if (!result.Succeeded) return result;

            State.Streaks[index] = updatedStreak;
            State.CheckIns.Add(checkIn);
            return OperationResult.Ok();
        });

    public Task<OperationResult> UndoCheckInAsync(string id) =>
        ExecuteWriteAsync(async session =>
        {
            var index = State.Streaks.FindIndex(x => x.Id == id);
            if (index < 0) return OperationResult.Fail("Streak could not be found.");

            var current = State.Streaks[index];
            var checkIn = State.CheckIns.LastOrDefault(x => x.StreakId == id && x.AtUtc == current.LastCheckInUtc);
            if (checkIn is null || !checkIn.CanUndo || current.Count != checkIn.Count ||
                current.Rule != checkIn.PreviousRule ||
                !StreakRules.CheckedInToday(current, Now, State.TimeZoneId) ||
                State.Recovery.Any(x => x.StreakId == id && x.AtUtc >= checkIn.AtUtc))
            {
                return OperationResult.Fail("This check-in can’t be undone because the streak has changed.");
            }

            var restored = current with
            {
                Count = checkIn.PreviousCount!.Value,
                DeadlineUtc = checkIn.PreviousDeadlineUtc!.Value,
                LastCheckInUtc = checkIn.PreviousLastCheckInUtc,
                FrozenUntilUtc = checkIn.PreviousFrozenUntilUtc
            };

            var result = await repository.UndoCheckInAsync(session.UserId, restored, checkIn.Id);
            if (!result.Succeeded) return result;

            State.Streaks[index] = restored;
            State.CheckIns.Remove(checkIn);
            return OperationResult.Ok();
        });

    public Task<OperationResult> SaveBalancesAsync(string id, int freezes, int restores) =>
        ExecuteWriteAsync(async session =>
        {
            var index = State.Streaks.FindIndex(x => x.Id == id);
            if (index < 0 || freezes < 0 || restores < 0)
                return OperationResult.Fail("Enter a whole number of zero or more for each balance.");

            var result = await repository.SaveBalancesAsync(session.UserId, id, freezes, restores);
            if (!result.Succeeded) return result;

            State.Streaks[index] = State.Streaks[index] with { Freezes = freezes, Restores = restores };
            return OperationResult.Ok();
        });

    public Task<OperationResult> RecordAsync(string streakId, RecoveryKind kind, string eventId) =>
        ExecuteWriteAsync(async session =>
        {
            if (State.Recovery.Any(x => x.Id == eventId)) return OperationResult.Ok();
            var index = State.Streaks.FindIndex(x => x.Id == streakId);
            if (index < 0) return OperationResult.Fail("Streak could not be found.");

            var streak = State.Streaks[index];
            var now = Now;
            var newEvents = new List<RecoveryEvent>();
            if (streak.DeadlineUtc <= now)
            {
                var expiry = ExpirationEvent(streak);
                if (State.Recovery.All(x => x.Id != expiry.Id)) newEvents.Add(expiry);
            }

            Streak updated;
            if (kind == RecoveryKind.Freeze && streak.Freezes > 0)
            {
                var baseTime = streak.DeadlineUtc > now ? streak.DeadlineUtc : now;
                var deadline = StreakRules.Deadline(streak.Rule, baseTime, State.TimeZoneId);
                updated = streak with { Freezes = streak.Freezes - 1, DeadlineUtc = deadline, FrozenUntilUtc = deadline };
                newEvents.Add(new RecoveryEvent(eventId, streakId, kind, now, streak.Freezes - 1));
            }
            else if (kind == RecoveryKind.Restore && streak.Restores > 0)
            {
                updated = streak with
                {
                    Restores = streak.Restores - 1,
                    FrozenUntilUtc = null,
                    DeadlineUtc = streak.DeadlineUtc > now ? streak.DeadlineUtc : StreakRules.Deadline(streak.Rule, now, State.TimeZoneId)
                };
                newEvents.Add(new RecoveryEvent(eventId, streakId, kind, now, streak.Restores - 1));
            }
            else
            {
                return OperationResult.Fail("There is no remaining balance for this event.");
            }

            var result = await repository.RecordRecoveryAsync(session.UserId, updated, newEvents);
            if (!result.Succeeded) return result;

            State.Streaks[index] = updated;
            State.Recovery.AddRange(newEvents);
            return OperationResult.Ok();
        });

    public void Tick() => Changed?.Invoke();

    public IEnumerable<RecoveryEvent> RecoveryActivity()
    {
        var now = Now;
        var currentExpirations = State.Streaks.Where(x => x.DeadlineUtc <= now).Select(ExpirationEvent);
        return State.Recovery.Concat(currentExpirations).DistinctBy(x => x.Id).OrderByDescending(x => x.AtUtc);
    }

    public async Task DeliverBrowserRemindersAsync()
    {
        if (_session is null || !State.Preferences.BrowserNotificationsEnabled) return;

        var now = Now;
        var preferences = State.Preferences;
        foreach (var streak in Lineup.Where(x => Status(x) is StreakStatus.OnTrack or StreakStatus.DueSoon or StreakStatus.Urgent))
        {
            var minutes = (streak.DeadlineUtc - now).TotalMinutes;
            var candidate = new[]
            {
                (preferences.UrgentEnabled, preferences.UrgentMinutes, "Urgent"),
                (preferences.DueSoonEnabled, preferences.DueSoonMinutes, "Due soon"),
                (preferences.EarlyEnabled, preferences.EarlyMinutes, "Early reminder")
            }.FirstOrDefault(x => x.Item1 && minutes <= x.Item2);
            if (!candidate.Item1) continue;

            var key = $"{_session.UserId}:{streak.Id}:{streak.DeadlineUtc.UtcTicks}:{candidate.Item3}";
            try
            {
                await js.InvokeVoidAsync("streaks.notifications.show", key, $"Streak reminder · {candidate.Item3}",
                    $"{streak.Name} on {streak.Platform} has {StreakRules.Countdown(streak.DeadlineUtc - now)} left.");
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException)
            {
            }
        }
    }

    public async Task RefreshAsync()
    {
        if (_session is null) return;

        await _writes.WaitAsync();
        try
        {
            State = HydrateSessionFields(await repository.LoadStateAsync(_session.UserId), _session);
            Changed?.Invoke();
        }
        finally
        {
            _writes.Release();
        }
    }

    private async Task<OperationResult> ExecuteWriteAsync(Func<AuthSession, Task<OperationResult>> action)
    {
        if (_session is not { } session)
            return OperationResult.Fail("Sign in to save changes.");

        await _writes.WaitAsync();
        try
        {
            var result = await action(session);
            if (result.Succeeded) Changed?.Invoke();
            return result;
        }
        catch (Exception ex)
        {
            return OperationResult.Fail(ex.Message);
        }
        finally
        {
            _writes.Release();
        }
    }

    private static RecoveryEvent ExpirationEvent(Streak streak) =>
        new($"expired-{streak.Id}-{streak.DeadlineUtc.UtcTicks}", streak.Id, RecoveryKind.Expired, streak.DeadlineUtc, 0);

    private static AppState HydrateSessionFields(AppState state, AuthSession session)
    {
        if (string.IsNullOrWhiteSpace(state.UserId)) state.UserId = session.UserId;
        if (string.IsNullOrWhiteSpace(state.Email)) state.Email = session.Email;
        if (string.IsNullOrWhiteSpace(state.ProfileName)) state.ProfileName = session.ProfileName;
        if (string.IsNullOrWhiteSpace(state.TimeZoneId)) state.TimeZoneId = "UTC";
        return state;
    }
}
