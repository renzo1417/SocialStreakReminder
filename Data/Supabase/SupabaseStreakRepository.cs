using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SocialStreakReminder.Data.Supabase;

public sealed class SupabaseStreakRepository(
    IHttpClientFactory httpClientFactory,
    SupabaseSessionManager sessions) : IStreakRepository
{
    public async Task<AppState> LoadStateAsync(string userId, CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var profileTask = GetRowsAsync<ProfileRow>($"rest/v1/profiles?id=eq.{encodedUser}&select=*", "Could not load profile.", ct);
        var streaksTask = GetRowsAsync<StreakRow>($"rest/v1/streaks?user_id=eq.{encodedUser}&order=deadline_utc.asc&select=*", "Could not load streaks.", ct);
        var checkInsTask = GetRowsAsync<CheckInRow>($"rest/v1/check_ins?user_id=eq.{encodedUser}&order=at_utc.asc&select=*", "Could not load check-ins.", ct);
        var recoveryTask = GetRowsAsync<RecoveryEventRow>($"rest/v1/recovery_events?user_id=eq.{encodedUser}&order=at_utc.asc&select=*", "Could not load recovery history.", ct);

        await Task.WhenAll(profileTask, streaksTask, checkInsTask, recoveryTask);

        var profile = profileTask.Result.FirstOrDefault();
        if (profile is null)
        {
            var session = await sessions.GetSessionAsync(ct);
            var upserted = await EnsureProfileRowAsync(userId, session?.ProfileName ?? "", session?.Email ?? "", ct);
            profile = upserted ?? new ProfileRow
            {
                Id = userId,
                ProfileName = session?.ProfileName ?? "",
                Email = session?.Email ?? ""
            };
        }

        var state = new AppState
        {
            UserId = userId,
            ProfileName = profile.ProfileName,
            Email = profile.Email,
            TimeZoneId = string.IsNullOrWhiteSpace(profile.TimeZoneId) ? "UTC" : profile.TimeZoneId,
            Preferences = profile.ToPreferences()
        };
        state.Streaks.AddRange(streaksTask.Result.Select(x => x.ToDomain()));
        state.CheckIns.AddRange(checkInsTask.Result.Select(x => x.ToDomain()));
        state.Recovery.AddRange(recoveryTask.Result.Select(x => x.ToDomain()));
        return state;
    }

    public async Task<OperationResult> SaveProfileAsync(string userId, string name, string email, CancellationToken ct = default)
    {
        var result = await SendOperationAsync(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "rest/v1/profiles")
            {
                Content = JsonContent.Create(new ProfileUpsertRow(userId, name, email), options: SupabaseJson.Options)
            };
            req.Headers.Add("Prefer", "resolution=merge-duplicates");
            return req;
        }, "Couldn’t save your profile. Try again.", ct);

        if (!result.Succeeded) return result;

        // Best-effort sync of user metadata in Supabase Auth.
        try
        {
            using var authSync = await SendAsync(() => new HttpRequestMessage(HttpMethod.Put, "auth/v1/user")
            {
                Content = JsonContent.Create(new { data = new { full_name = name } }, options: SupabaseJson.Options)
            }, ct);
        }
        catch
        {
        }

        await sessions.UpdateIdentityAsync(name, email, ct);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> SaveTimeZoneAsync(
        string userId,
        string timeZoneId,
        IReadOnlyList<Streak> updatedStreaks,
        CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var profileResult = await SendOperationAsync(() => new HttpRequestMessage(HttpMethod.Patch, $"rest/v1/profiles?id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(new ProfileTimeZonePatch(timeZoneId), options: SupabaseJson.Options)
        }, "Couldn’t save your time zone. Try again.", ct);

        if (!profileResult.Succeeded) return profileResult;

        foreach (var streak in updatedStreaks)
        {
            var encodedId = Uri.EscapeDataString(streak.Id);
            var patchResult = await SendOperationAsync(() => new HttpRequestMessage(
                HttpMethod.Patch,
                $"rest/v1/streaks?id=eq.{encodedId}&user_id=eq.{encodedUser}")
            {
                Content = JsonContent.Create(new StreakDeadlinePatch(streak.DeadlineUtc), options: SupabaseJson.Options)
            }, "Couldn’t update streak deadlines for the new time zone.", ct);

            if (!patchResult.Succeeded) return patchResult;
        }

        return OperationResult.Ok();
    }

    public Task<OperationResult> SavePreferencesAsync(string userId, ReminderPreferences preferences, CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        return SendOperationAsync(() => new HttpRequestMessage(HttpMethod.Patch, $"rest/v1/profiles?id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(ProfilePreferencesPatch.FromDomain(preferences), options: SupabaseJson.Options)
        }, "Couldn’t save preferences. Try again.", ct);
    }

    public Task<OperationResult> SaveStreakAsync(string userId, Streak streak, bool isNew, CancellationToken ct = default)
    {
        if (isNew)
        {
            return SendOperationAsync(() => new HttpRequestMessage(HttpMethod.Post, "rest/v1/streaks")
            {
                Content = JsonContent.Create(StreakRow.FromDomain(userId, streak), options: SupabaseJson.Options)
            }, "Couldn’t add this streak. Try again.", ct);
        }

        var encodedUser = Uri.EscapeDataString(userId);
        var encodedId = Uri.EscapeDataString(streak.Id);
        return SendOperationAsync(() => new HttpRequestMessage(
            HttpMethod.Patch,
            $"rest/v1/streaks?id=eq.{encodedId}&user_id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(
                new StreakUpdatePatch(streak.Name, streak.Platform, streak.Count, streak.Rule.ToString(), streak.DeadlineUtc),
                options: SupabaseJson.Options)
        }, "Couldn’t save this streak. Try again.", ct);
    }

    public Task<OperationResult> DeleteStreakAsync(string userId, string streakId, CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var encodedId = Uri.EscapeDataString(streakId);
        return SendOperationAsync(
            () => new HttpRequestMessage(HttpMethod.Delete, $"rest/v1/streaks?id=eq.{encodedId}&user_id=eq.{encodedUser}"),
            "Couldn’t delete this streak. Try again.",
            ct);
    }

    public async Task<OperationResult> RecordCheckInAsync(string userId, Streak updatedStreak, CheckIn checkIn, CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var encodedId = Uri.EscapeDataString(updatedStreak.Id);

        var streakResult = await SendOperationAsync(() => new HttpRequestMessage(
            HttpMethod.Patch,
            $"rest/v1/streaks?id=eq.{encodedId}&user_id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(
                new StreakCheckInPatch(updatedStreak.Count, updatedStreak.DeadlineUtc, updatedStreak.LastCheckInUtc, updatedStreak.FrozenUntilUtc),
                options: SupabaseJson.Options)
        }, "Couldn’t save your check-in. Try again.", ct);

        if (!streakResult.Succeeded) return streakResult;

        return await SendOperationAsync(() => new HttpRequestMessage(HttpMethod.Post, "rest/v1/check_ins")
        {
            Content = JsonContent.Create(CheckInRow.FromDomain(userId, checkIn), options: SupabaseJson.Options)
        }, "Couldn’t record your check-in history. Try again.", ct);
    }

    public async Task<OperationResult> UndoCheckInAsync(string userId, Streak restoredStreak, string checkInId, CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var encodedStreak = Uri.EscapeDataString(restoredStreak.Id);
        var encodedCheckIn = Uri.EscapeDataString(checkInId);

        var streakResult = await SendOperationAsync(() => new HttpRequestMessage(
            HttpMethod.Patch,
            $"rest/v1/streaks?id=eq.{encodedStreak}&user_id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(
                new StreakCheckInPatch(restoredStreak.Count, restoredStreak.DeadlineUtc, restoredStreak.LastCheckInUtc, restoredStreak.FrozenUntilUtc),
                options: SupabaseJson.Options)
        }, "Couldn’t undo your check-in. Try again.", ct);

        if (!streakResult.Succeeded) return streakResult;

        return await SendOperationAsync(
            () => new HttpRequestMessage(HttpMethod.Delete, $"rest/v1/check_ins?id=eq.{encodedCheckIn}&user_id=eq.{encodedUser}"),
            "Couldn’t remove the check-in entry. Try again.",
            ct);
    }

    public Task<OperationResult> SaveBalancesAsync(string userId, string streakId, int freezes, int restores, CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var encodedId = Uri.EscapeDataString(streakId);
        return SendOperationAsync(() => new HttpRequestMessage(
            HttpMethod.Patch,
            $"rest/v1/streaks?id=eq.{encodedId}&user_id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(new StreakBalancePatch(freezes, restores), options: SupabaseJson.Options)
        }, "Couldn’t save the balance. Try again.", ct);
    }

    public async Task<OperationResult> RecordRecoveryAsync(
        string userId,
        Streak updatedStreak,
        IReadOnlyList<RecoveryEvent> newEvents,
        CancellationToken ct = default)
    {
        var encodedUser = Uri.EscapeDataString(userId);
        var encodedId = Uri.EscapeDataString(updatedStreak.Id);

        var streakResult = await SendOperationAsync(() => new HttpRequestMessage(
            HttpMethod.Patch,
            $"rest/v1/streaks?id=eq.{encodedId}&user_id=eq.{encodedUser}")
        {
            Content = JsonContent.Create(
                new StreakRecoveryPatch(updatedStreak.Freezes, updatedStreak.Restores, updatedStreak.DeadlineUtc, updatedStreak.FrozenUntilUtc),
                options: SupabaseJson.Options)
        }, "Couldn’t save your event. Try again.", ct);

        if (!streakResult.Succeeded || newEvents.Count == 0) return streakResult;

        var rows = newEvents.Select(evt => RecoveryEventRow.FromDomain(userId, evt)).ToArray();
        return await SendOperationAsync(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "rest/v1/recovery_events")
            {
                Content = JsonContent.Create(rows, options: SupabaseJson.Options)
            };
            req.Headers.Add("Prefer", "resolution=ignore-duplicates");
            return req;
        }, "Couldn’t record the recovery event. Try again.", ct);
    }

    private async Task<ProfileRow?> EnsureProfileRowAsync(string userId, string name, string email, CancellationToken ct)
    {
        using var response = await SendAsync(() =>
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "rest/v1/profiles")
            {
                Content = JsonContent.Create(new ProfileUpsertRow(userId, name, email), options: SupabaseJson.Options)
            };
            req.Headers.Add("Prefer", "resolution=merge-duplicates,return=representation");
            return req;
        }, ct);

        if (!response.IsSuccessStatusCode) return null;
        var rows = await response.Content.ReadFromJsonAsync<List<ProfileRow>>(SupabaseJson.Options, ct);
        return rows?.FirstOrDefault();
    }

    private async Task<List<T>> GetRowsAsync<T>(string uri, string fallbackError, CancellationToken ct)
    {
        using var response = await SendAsync(() => new HttpRequestMessage(HttpMethod.Get, uri), ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(SupabaseErrorParser.Format(body, response.StatusCode, fallbackError));

        return JsonSerializer.Deserialize<List<T>>(body, SupabaseJson.Options) ?? [];
    }

    private async Task<OperationResult> SendOperationAsync(
        Func<HttpRequestMessage> buildRequest,
        string fallbackError,
        CancellationToken ct)
    {
        try
        {
            using var response = await SendAsync(buildRequest, ct);
            if (response.IsSuccessStatusCode) return OperationResult.Ok();

            var body = await response.Content.ReadAsStringAsync(ct);
            return OperationResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, fallbackError));
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Fail(ex.Message);
        }
    }

    private async Task<HttpResponseMessage> SendAsync(Func<HttpRequestMessage> buildRequest, CancellationToken ct)
    {
        var token = await sessions.GetAccessTokenAsync(false, ct);
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Your session has expired. Please sign in again.");

        var client = httpClientFactory.CreateClient("Supabase");
        var request = buildRequest();
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request, ct);

        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        response.Dispose();
        var refreshed = await sessions.GetAccessTokenAsync(forceRefresh: true, ct);
        if (string.IsNullOrWhiteSpace(refreshed))
            throw new InvalidOperationException("Your session has expired. Please sign in again.");

        var retry = buildRequest();
        retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", refreshed);
        return await client.SendAsync(retry, ct);
    }
}
