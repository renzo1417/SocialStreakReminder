using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SocialStreakReminder.Data.Supabase;

internal static class SupabaseJson
{
    // Default IgnoreCondition = Never ensures nullable columns (e.g., last_check_in_utc, frozen_until_utc)
    // serialize explicit nulls on PATCH requests.
    internal static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}

internal sealed record StoredSupabaseSession(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset ExpiresAtUtc,
    string UserId,
    string Email,
    string ProfileName);

internal sealed record SupabaseAuthResponse
{
    [JsonPropertyName("access_token")] public string? AccessToken { get; init; }
    [JsonPropertyName("refresh_token")] public string? RefreshToken { get; init; }
    [JsonPropertyName("expires_in")] public int ExpiresIn { get; init; }
    [JsonPropertyName("user")] public SupabaseUserDto? User { get; init; }
    [JsonPropertyName("id")] public string? Id { get; init; }
    [JsonPropertyName("email")] public string? Email { get; init; }
    [JsonPropertyName("user_metadata")] public SupabaseUserMetadataDto? UserMetadata { get; init; }
    [JsonPropertyName("identities")] public List<JsonElement>? Identities { get; init; }

    public SupabaseUserDto? EffectiveUser =>
        User ?? (!string.IsNullOrWhiteSpace(Id)
            ? new SupabaseUserDto { Id = Id, Email = Email, UserMetadata = UserMetadata, Identities = Identities }
            : null);
}

internal sealed record SupabaseUserDto
{
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    [JsonPropertyName("email")] public string? Email { get; init; }
    [JsonPropertyName("user_metadata")] public SupabaseUserMetadataDto? UserMetadata { get; init; }
    [JsonPropertyName("identities")] public List<JsonElement>? Identities { get; init; }
}

internal sealed record SupabaseUserMetadataDto
{
    [JsonPropertyName("full_name")] public string? FullName { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
}

internal sealed record SupabaseErrorDto
{
    [JsonPropertyName("code")] public JsonElement? Code { get; init; }
    [JsonPropertyName("error_code")] public string? ErrorCode { get; init; }
    [JsonPropertyName("error")] public string? Error { get; init; }
    [JsonPropertyName("error_description")] public string? ErrorDescription { get; init; }
    [JsonPropertyName("msg")] public string? Msg { get; init; }
    [JsonPropertyName("message")] public string? Message { get; init; }
}

internal sealed record ProfileRow
{
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    [JsonPropertyName("profile_name")] public string ProfileName { get; init; } = "";
    [JsonPropertyName("email")] public string Email { get; init; } = "";
    [JsonPropertyName("time_zone_id")] public string TimeZoneId { get; init; } = "UTC";
    [JsonPropertyName("urgent_minutes")] public int UrgentMinutes { get; init; } = 60;
    [JsonPropertyName("due_soon_minutes")] public int DueSoonMinutes { get; init; } = 240;
    [JsonPropertyName("early_minutes")] public int EarlyMinutes { get; init; } = 720;
    [JsonPropertyName("urgent_enabled")] public bool UrgentEnabled { get; init; } = true;
    [JsonPropertyName("due_soon_enabled")] public bool DueSoonEnabled { get; init; } = true;
    [JsonPropertyName("early_enabled")] public bool EarlyEnabled { get; init; }
    [JsonPropertyName("browser_notifications_enabled")] public bool BrowserNotificationsEnabled { get; init; }

    public ReminderPreferences ToPreferences() => new()
    {
        UrgentMinutes = UrgentMinutes > 0 ? UrgentMinutes : 60,
        DueSoonMinutes = DueSoonMinutes > 0 ? DueSoonMinutes : 240,
        EarlyMinutes = EarlyMinutes > 0 ? EarlyMinutes : 720,
        UrgentEnabled = UrgentEnabled,
        DueSoonEnabled = DueSoonEnabled,
        EarlyEnabled = EarlyEnabled,
        BrowserNotificationsEnabled = BrowserNotificationsEnabled
    };
}

internal sealed record ProfileUpsertRow(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("profile_name")] string ProfileName,
    [property: JsonPropertyName("email")] string Email);

internal sealed record ProfileTimeZonePatch(
    [property: JsonPropertyName("time_zone_id")] string TimeZoneId);

internal sealed record ProfilePreferencesPatch(
    [property: JsonPropertyName("urgent_minutes")] int UrgentMinutes,
    [property: JsonPropertyName("due_soon_minutes")] int DueSoonMinutes,
    [property: JsonPropertyName("early_minutes")] int EarlyMinutes,
    [property: JsonPropertyName("urgent_enabled")] bool UrgentEnabled,
    [property: JsonPropertyName("due_soon_enabled")] bool DueSoonEnabled,
    [property: JsonPropertyName("early_enabled")] bool EarlyEnabled,
    [property: JsonPropertyName("browser_notifications_enabled")] bool BrowserNotificationsEnabled)
{
    public static ProfilePreferencesPatch FromDomain(ReminderPreferences prefs) => new(
        prefs.UrgentMinutes,
        prefs.DueSoonMinutes,
        prefs.EarlyMinutes,
        prefs.UrgentEnabled,
        prefs.DueSoonEnabled,
        prefs.EarlyEnabled,
        prefs.BrowserNotificationsEnabled);
}

internal sealed record StreakRow
{
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    [JsonPropertyName("user_id")] public string UserId { get; init; } = "";
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    [JsonPropertyName("platform")] public string Platform { get; init; } = "";
    [JsonPropertyName("count")] public int Count { get; init; }
    [JsonPropertyName("rule")] public string Rule { get; init; } = nameof(ResetRule.Midnight);
    [JsonPropertyName("deadline_utc")] public DateTimeOffset DeadlineUtc { get; init; }
    [JsonPropertyName("last_check_in_utc")] public DateTimeOffset? LastCheckInUtc { get; init; }
    [JsonPropertyName("frozen_until_utc")] public DateTimeOffset? FrozenUntilUtc { get; init; }
    [JsonPropertyName("freezes")] public int Freezes { get; init; }
    [JsonPropertyName("restores")] public int Restores { get; init; }

    public Streak ToDomain() => new()
    {
        Id = Id,
        UserId = UserId,
        Name = Name,
        Platform = Platform,
        Count = Count,
        Rule = Enum.TryParse<ResetRule>(Rule, ignoreCase: true, out var parsed) ? parsed : ResetRule.Midnight,
        DeadlineUtc = DeadlineUtc,
        LastCheckInUtc = LastCheckInUtc,
        FrozenUntilUtc = FrozenUntilUtc,
        Freezes = Freezes,
        Restores = Restores
    };

    public static StreakRow FromDomain(string userId, Streak streak) => new()
    {
        Id = streak.Id,
        UserId = userId,
        Name = streak.Name,
        Platform = streak.Platform,
        Count = streak.Count,
        Rule = streak.Rule.ToString(),
        DeadlineUtc = streak.DeadlineUtc,
        LastCheckInUtc = streak.LastCheckInUtc,
        FrozenUntilUtc = streak.FrozenUntilUtc,
        Freezes = streak.Freezes,
        Restores = streak.Restores
    };
}

internal sealed record StreakUpdatePatch(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("platform")] string Platform,
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("rule")] string Rule,
    [property: JsonPropertyName("deadline_utc")] DateTimeOffset DeadlineUtc);

internal sealed record StreakCheckInPatch(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("deadline_utc")] DateTimeOffset DeadlineUtc,
    [property: JsonPropertyName("last_check_in_utc")] DateTimeOffset? LastCheckInUtc,
    [property: JsonPropertyName("frozen_until_utc")] DateTimeOffset? FrozenUntilUtc);

internal sealed record StreakDeadlinePatch(
    [property: JsonPropertyName("deadline_utc")] DateTimeOffset DeadlineUtc);

internal sealed record StreakBalancePatch(
    [property: JsonPropertyName("freezes")] int Freezes,
    [property: JsonPropertyName("restores")] int Restores);

internal sealed record StreakRecoveryPatch(
    [property: JsonPropertyName("freezes")] int Freezes,
    [property: JsonPropertyName("restores")] int Restores,
    [property: JsonPropertyName("deadline_utc")] DateTimeOffset DeadlineUtc,
    [property: JsonPropertyName("frozen_until_utc")] DateTimeOffset? FrozenUntilUtc);

internal sealed record CheckInRow
{
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    [JsonPropertyName("user_id")] public string UserId { get; init; } = "";
    [JsonPropertyName("streak_id")] public string StreakId { get; init; } = "";
    [JsonPropertyName("at_utc")] public DateTimeOffset AtUtc { get; init; }
    [JsonPropertyName("count")] public int Count { get; init; }
    [JsonPropertyName("previous_count")] public int? PreviousCount { get; init; }
    [JsonPropertyName("previous_deadline_utc")] public DateTimeOffset? PreviousDeadlineUtc { get; init; }
    [JsonPropertyName("previous_last_check_in_utc")] public DateTimeOffset? PreviousLastCheckInUtc { get; init; }
    [JsonPropertyName("previous_frozen_until_utc")] public DateTimeOffset? PreviousFrozenUntilUtc { get; init; }
    [JsonPropertyName("previous_rule")] public string? PreviousRule { get; init; }

    public CheckIn ToDomain()
    {
        ResetRule? rule = Enum.TryParse<ResetRule>(PreviousRule, ignoreCase: true, out var parsed) ? parsed : null;
        return new CheckIn(
            Id,
            StreakId,
            AtUtc,
            Count,
            PreviousCount,
            PreviousDeadlineUtc,
            PreviousLastCheckInUtc,
            PreviousFrozenUntilUtc,
            rule);
    }

    public static CheckInRow FromDomain(string userId, CheckIn checkIn) => new()
    {
        Id = checkIn.Id,
        UserId = userId,
        StreakId = checkIn.StreakId,
        AtUtc = checkIn.AtUtc,
        Count = checkIn.Count,
        PreviousCount = checkIn.PreviousCount,
        PreviousDeadlineUtc = checkIn.PreviousDeadlineUtc,
        PreviousLastCheckInUtc = checkIn.PreviousLastCheckInUtc,
        PreviousFrozenUntilUtc = checkIn.PreviousFrozenUntilUtc,
        PreviousRule = checkIn.PreviousRule?.ToString()
    };
}

internal sealed record RecoveryEventRow
{
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    [JsonPropertyName("user_id")] public string UserId { get; init; } = "";
    [JsonPropertyName("streak_id")] public string StreakId { get; init; } = "";
    [JsonPropertyName("kind")] public string Kind { get; init; } = "";
    [JsonPropertyName("at_utc")] public DateTimeOffset AtUtc { get; init; }
    [JsonPropertyName("remaining")] public int Remaining { get; init; }

    public RecoveryEvent ToDomain() => new(
        Id,
        StreakId,
        Enum.TryParse<RecoveryKind>(Kind, ignoreCase: true, out var parsed) ? parsed : RecoveryKind.Expired,
        AtUtc,
        Remaining);

    public static RecoveryEventRow FromDomain(string userId, RecoveryEvent evt) => new()
    {
        Id = evt.Id,
        UserId = userId,
        StreakId = evt.StreakId,
        Kind = evt.Kind.ToString(),
        AtUtc = evt.AtUtc,
        Remaining = evt.Remaining
    };
}

internal static class SupabaseErrorParser
{
    internal static string Format(string? body, HttpStatusCode status, string fallback)
    {
        string? code = null;
        string? message = null;

        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                var dto = JsonSerializer.Deserialize<SupabaseErrorDto>(body, SupabaseJson.Options);
                if (dto is not null)
                {
                    code = dto.ErrorCode;
                    if (string.IsNullOrWhiteSpace(code) && dto.Code is { ValueKind: JsonValueKind.String } c)
                        code = c.GetString();

                    message = FirstNonEmpty(dto.Msg, dto.ErrorDescription, dto.Message, dto.Error);
                }
            }
            catch (JsonException)
            {
            }
        }

        if (string.Equals(code, "PGRST205", StringComparison.OrdinalIgnoreCase))
            return "Supabase tables are not set up yet. Run supabase/schema.sql in your Supabase SQL Editor first.";

        if (string.Equals(code, "invalid_credentials", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(message, "Invalid login credentials", StringComparison.OrdinalIgnoreCase))
            return "The email or password is incorrect.";

        if (string.Equals(code, "email_not_confirmed", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(message, "Email not confirmed", StringComparison.OrdinalIgnoreCase))
            return "Please verify your email address before signing in.";

        if (string.Equals(code, "user_already_exists", StringComparison.OrdinalIgnoreCase) ||
            (message?.Contains("already registered", StringComparison.OrdinalIgnoreCase) ?? false))
            return "An account with this email already exists. Try signing in.";

        if (status == HttpStatusCode.TooManyRequests ||
            string.Equals(code, "over_email_send_rate_limit", StringComparison.OrdinalIgnoreCase))
            return "Too many requests right now. Please wait a moment and try again.";

        if (string.Equals(code, "same_password", StringComparison.OrdinalIgnoreCase))
            return "Your new password must be different from your current password.";

        return string.IsNullOrWhiteSpace(message) ? fallback : message;
    }

    private static string? FirstNonEmpty(params string?[] candidates) =>
        candidates.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
}
