using System.Text.Json;
using Microsoft.JSInterop;

namespace SocialStreakReminder.Data;

public sealed class DemoStore(IJSRuntime js, TimeProvider clock)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly SemaphoreSlim _writes = new(1, 1);
    private string? _session;

    public DemoState State { get; private set; } = new();
    public DateTimeOffset Now => clock.GetUtcNow();
    public bool Ready { get; private set; }
    public bool IsSignedIn => _session is not null;
    public bool LoadFailed { get; private set; }
    public event Action? Changed;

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
            _session = await js.InvokeAsync<string?>("streaks.session");
            if (_session is not null)
            {
                var saved = await LoadAsync();
                State = Read(saved) ?? CreateSample(_session == "sample");
            }
            LoadFailed = false;
        }
        catch (Exception ex) when (ex is JSException or JsonException)
        {
            LoadFailed = true;
        }

        Ready = true;
        Changed?.Invoke();
    }

    public async Task SignInAsync(bool sample, string? name = null, string? email = null)
    {
        var key = sample ? "sample" : "new";
        var initial = CreateSample(sample);
        if (!sample)
        {
            initial.ProfileName = string.IsNullOrWhiteSpace(name) ? "New member" : name.Trim();
            initial.Email = string.IsNullOrWhiteSpace(email) ? "demo@example.com" : email.Trim();
        }

        _session = key;
        var saved = await LoadAsync();
        State = Read(saved) ?? initial;
        if (saved is null)
        {
            await js.InvokeVoidAsync("streaks.seed", key, JsonSerializer.Serialize(initial, JsonOptions));
            State = Read(await LoadAsync()) ?? initial;
        }
        else if (!sample && (!string.IsNullOrWhiteSpace(name) || !string.IsNullOrWhiteSpace(email)))
        {
            await SaveProfileAsync(initial.ProfileName, initial.Email);
        }

        await js.InvokeVoidAsync("streaks.select", key);
        LoadFailed = false;
        Ready = true;
        Changed?.Invoke();
    }

    public async Task SignOutAsync()
    {
        await js.InvokeVoidAsync("streaks.select", (string?)null);
        _session = null;
        State = new();
        Changed?.Invoke();
    }

    public async Task SavePreferencesAsync(ReminderPreferences preferences) =>
        await UpdateAsync(state =>
        {
            state.Preferences = preferences;
            return true;
        });

    public async Task SaveProfileAsync(string name, string email) =>
        await UpdateAsync(state =>
        {
            state.ProfileName = name.Trim();
            state.Email = email.Trim();
            return true;
        });

    public async Task SaveTimeZoneAsync(string zone) =>
        await UpdateAsync(state =>
        {
            if (!StreakRules.TimeZones.Contains(zone)) return false;
            var now = Now;
            var oldZone = state.TimeZoneId;
            state.TimeZoneId = zone;
            for (var i = 0; i < state.Streaks.Count; i++)
            {
                var streak = state.Streaks[i];
                if (streak.Rule != ResetRule.Midnight || streak.DeadlineUtc <= now || streak.FrozenUntilUtc > now) continue;
                var checkedIn = StreakRules.CheckedInToday(streak, now, oldZone) && StreakRules.CheckedInToday(streak, now, zone);
                var deadline = checkedIn ? StreakRules.DeadlineAfterCheckIn(streak.Rule, now, zone) : StreakRules.NextMidnight(now, zone);
                state.Streaks[i] = streak with { DeadlineUtc = deadline };
            }
            return true;
        });

    public Task<bool> SaveStreakAsync(Streak input) =>
        UpdateAsync(state =>
        {
            if (string.IsNullOrWhiteSpace(input.Name) || input.Count < 0 || !StreakRules.Platforms.Contains(input.Platform)) return false;
            var now = Now;
            var index = state.Streaks.FindIndex(x => x.Id == input.Id);
            if (index < 0)
            {
                state.Streaks.Add(input with { Name = input.Name.Trim(), DeadlineUtc = StreakRules.Deadline(input.Rule, now, state.TimeZoneId) });
                return true;
            }

            var existing = state.Streaks[index];
            var deadline = existing.DeadlineUtc;
            if (existing.Rule != input.Rule && existing.DeadlineUtc > now && !(existing.FrozenUntilUtc > now))
            {
                deadline = StreakRules.CheckedInToday(existing, now, state.TimeZoneId)
                    ? StreakRules.DeadlineAfterCheckIn(input.Rule, existing.LastCheckInUtc!.Value, state.TimeZoneId)
                    : StreakRules.Deadline(input.Rule, now, state.TimeZoneId);
            }

            state.Streaks[index] = existing with
            {
                Name = input.Name.Trim(), Platform = input.Platform, Count = input.Count, Rule = input.Rule, DeadlineUtc = deadline
            };
            return true;
        });

    public Task<bool> CheckInAsync(string id) =>
        UpdateAsync(state =>
        {
            var index = state.Streaks.FindIndex(x => x.Id == id);
            if (index < 0) return false;
            var streak = state.Streaks[index];
            var now = Now;
            if (streak.DeadlineUtc <= now || streak.Count == int.MaxValue || StreakRules.CheckedInToday(streak, now, state.TimeZoneId)) return false;

            var count = streak.Count + 1;
            state.Streaks[index] = streak with
            {
                Count = count,
                LastCheckInUtc = now,
                FrozenUntilUtc = null,
                DeadlineUtc = StreakRules.DeadlineAfterCheckIn(streak.Rule, now, state.TimeZoneId)
            };
            state.CheckIns.Add(new(id, now, count, streak));
            return true;
        });

    public Task<bool> UndoCheckInAsync(string id) =>
        UpdateAsync(state =>
        {
            var index = state.Streaks.FindIndex(x => x.Id == id);
            if (index < 0) return false;
            var current = state.Streaks[index];
            var checkIn = state.CheckIns.LastOrDefault(x => x.StreakId == id && x.AtUtc == current.LastCheckInUtc);
            if (checkIn?.Before is not { } before || current.Count != checkIn.Count || current.Rule != before.Rule ||
                !StreakRules.CheckedInToday(current, Now, state.TimeZoneId) ||
                state.Recovery.Any(x => x.StreakId == id && x.AtUtc >= checkIn.AtUtc))
                return false;

            state.Streaks[index] = current with
            {
                Count = before.Count, DeadlineUtc = before.DeadlineUtc,
                LastCheckInUtc = before.LastCheckInUtc, FrozenUntilUtc = before.FrozenUntilUtc
            };
            state.CheckIns.Remove(checkIn);
            return true;
        });

    public Task<bool> SaveBalancesAsync(string id, int freezes, int restores) =>
        UpdateAsync(state =>
        {
            var index = state.Streaks.FindIndex(x => x.Id == id);
            if (index < 0 || freezes < 0 || restores < 0) return false;
            state.Streaks[index] = state.Streaks[index] with { Freezes = freezes, Restores = restores };
            return true;
        });

    public Task<bool> RecordAsync(string streakId, RecoveryKind kind, string eventId) =>
        UpdateAsync(state =>
        {
            if (state.Recovery.Any(x => x.Id == eventId)) return true;
            var index = state.Streaks.FindIndex(x => x.Id == streakId);
            if (index < 0) return false;
            var streak = state.Streaks[index];
            var now = Now;
            if (kind == RecoveryKind.Freeze && streak.Freezes > 0)
            {
                RecordExpiration(state, streak, now);
                var baseTime = streak.DeadlineUtc > now ? streak.DeadlineUtc : now;
                var deadline = StreakRules.Deadline(streak.Rule, baseTime, state.TimeZoneId);
                state.Streaks[index] = streak with { Freezes = streak.Freezes - 1, DeadlineUtc = deadline, FrozenUntilUtc = deadline };
                state.Recovery.Add(new(eventId, streakId, kind, now, streak.Freezes - 1));
                return true;
            }

            if (kind != RecoveryKind.Restore || streak.Restores <= 0) return false;
            RecordExpiration(state, streak, now);
            state.Streaks[index] = streak with
            {
                Restores = streak.Restores - 1,
                FrozenUntilUtc = null,
                DeadlineUtc = streak.DeadlineUtc > now ? streak.DeadlineUtc : StreakRules.Deadline(streak.Rule, now, state.TimeZoneId)
            };
            state.Recovery.Add(new(eventId, streakId, kind, now, streak.Restores - 1));
            return true;
        });

    public void Tick() => Changed?.Invoke();

    public IEnumerable<RecoveryEvent> RecoveryActivity()
    {
        var now = Now;
        var currentExpirations = State.Streaks.Where(x => x.DeadlineUtc <= now).Select(ExpirationEvent);
        return State.Recovery.Concat(currentExpirations).DistinctBy(x => x.Id).OrderByDescending(x => x.AtUtc);
    }

    private static RecoveryEvent ExpirationEvent(Streak streak) =>
        new($"expired-{streak.Id}-{streak.DeadlineUtc.UtcTicks}", streak.Id, RecoveryKind.Expired, streak.DeadlineUtc, 0);

    private static void RecordExpiration(DemoState state, Streak streak, DateTimeOffset now)
    {
        if (streak.DeadlineUtc > now) return;
        var expiry = ExpirationEvent(streak);
        if (state.Recovery.All(x => x.Id != expiry.Id)) state.Recovery.Add(expiry);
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

            var key = $"{_session}:{streak.Id}:{streak.DeadlineUtc.UtcTicks}:{candidate.Item3}";
            await js.InvokeVoidAsync("streaks.notifications.show", key, $"Streak reminder · {candidate.Item3}",
                $"{streak.Name} on {streak.Platform} has {StreakRules.Countdown(streak.DeadlineUtc - now)} left.");
        }
    }

    public async Task RefreshAsync()
    {
        if (_session is null) return;
        await _writes.WaitAsync();
        try
        {
            State = Read(await LoadAsync()) ?? State;
            Changed?.Invoke();
        }
        finally
        {
            _writes.Release();
        }
    }

    private async Task<bool> UpdateAsync(Func<DemoState, bool> update)
    {
        if (_session is null) return false;

        await _writes.WaitAsync();
        try
        {
            for (var attempt = 0; attempt < 4; attempt++)
            {
                var saved = await LoadAsync();
                var current = Read(saved) ?? State;
                if (!update(current))
                {
                    State = current;
                    Changed?.Invoke();
                    return false;
                }

                var json = JsonSerializer.Serialize(current, JsonOptions);
                var savedSuccessfully = await js.InvokeAsync<bool>("streaks.write", _session, saved?.Version ?? 0, json);
                if (!savedSuccessfully) continue;

                State = current;
                Changed?.Invoke();
                return true;
            }
            return false;
        }
        finally
        {
            _writes.Release();
        }
    }

    private ValueTask<StoredState?> LoadAsync() => js.InvokeAsync<StoredState?>("streaks.read", _session);
    private static DemoState? Read(StoredState? saved) =>
        saved is null ? null : JsonSerializer.Deserialize<DemoState>(saved.Data, JsonOptions);

    private DemoState CreateSample(bool sample)
    {
        var now = Now;
        var state = new DemoState();
        if (!sample) return state;

        state.Streaks.AddRange([
            new() { Id = "mika", Name = "Mika Santos", Platform = "Snapchat", Count = 127, Rule = ResetRule.Rolling,
                DeadlineUtc = now.AddMinutes(44), LastCheckInUtc = now.AddDays(-1), Freezes = 1, Restores = 1 },
            new() { Id = "jules", Name = "Jules Reyes", Platform = "TikTok", Count = 38, Rule = ResetRule.Midnight,
                DeadlineUtc = now.AddMinutes(188), LastCheckInUtc = now.AddDays(-1) },
            new() { Id = "spanish", Name = "Spanish practice", Platform = "Duolingo", Count = 63, Rule = ResetRule.Midnight,
                DeadlineUtc = now.AddMinutes(504), LastCheckInUtc = now.AddDays(-1), Freezes = 2, Restores = 1 },
            new() { Id = "lea", Name = "Lea Cruz", Platform = "BeReal", Count = 21, Rule = ResetRule.Rolling,
                DeadlineUtc = now.AddHours(23), LastCheckInUtc = now }
        ]);
        state.CheckIns.AddRange(state.Streaks.SelectMany(streak => Enumerable.Range(streak.Id == "lea" ? 0 : 1, 3)
            .Select(age => new CheckIn(streak.Id, now.AddDays(-age), streak.Count - age + (streak.Id == "lea" ? 0 : 1)))));
        state.Recovery.Add(new("sample-freeze", "spanish", RecoveryKind.Freeze, now.AddDays(-4), 2));
        state.Recovery.Add(new("sample-restore", "mika", RecoveryKind.Restore, now.AddDays(-11), 1));
        state.Recovery.Add(new("sample-expired", "spanish", RecoveryKind.Expired, now.AddDays(-12), 0));
        return state;
    }

    private sealed record StoredState(int Version, string Data);
}
