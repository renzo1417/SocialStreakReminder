namespace SocialStreakReminder.Data;

public enum ResetRule { Midnight, Rolling }
public enum StreakStatus { Urgent, DueSoon, OnTrack, Done, Expired, Frozen }
public enum ReminderTier { Urgent, DueSoon, Early }
public enum RecoveryKind { Freeze, Restore, Expired }

public sealed record ReminderPreferences
{
    public int UrgentMinutes { get; init; } = 60;
    public int DueSoonMinutes { get; init; } = 240;
    public int EarlyMinutes { get; init; } = 720;
    public bool UrgentEnabled { get; init; } = true;
    public bool DueSoonEnabled { get; init; } = true;
    public bool EarlyEnabled { get; init; }
    public bool BrowserNotificationsEnabled { get; init; }
}

public sealed record Streak
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string UserId { get; init; } = "";
    public string Name { get; init; } = "";
    public string Platform { get; init; } = "";
    public int Count { get; init; }
    public ResetRule Rule { get; init; }
    public DateTimeOffset DeadlineUtc { get; init; }
    public DateTimeOffset? LastCheckInUtc { get; init; }
    public DateTimeOffset? FrozenUntilUtc { get; init; }
    public int Freezes { get; init; }
    public int Restores { get; init; }
}

public sealed record CheckIn(
    string Id,
    string StreakId,
    DateTimeOffset AtUtc,
    int Count,
    int? PreviousCount = null,
    DateTimeOffset? PreviousDeadlineUtc = null,
    DateTimeOffset? PreviousLastCheckInUtc = null,
    DateTimeOffset? PreviousFrozenUntilUtc = null,
    ResetRule? PreviousRule = null)
{
    public bool CanUndo => PreviousCount.HasValue && PreviousDeadlineUtc.HasValue && PreviousRule.HasValue;
}

public sealed record RecoveryEvent(string Id, string StreakId, RecoveryKind Kind, DateTimeOffset AtUtc, int Remaining);
public sealed record ReminderEntry(Streak Streak, ReminderTier Tier, TimeSpan Remaining, DateTimeOffset TriggerAtUtc);

public sealed class AppState
{
    public string UserId { get; set; } = "";
    public string ProfileName { get; set; } = "";
    public string Email { get; set; } = "";
    public string TimeZoneId { get; set; } = "UTC";
    public ReminderPreferences Preferences { get; set; } = new();
    public List<Streak> Streaks { get; init; } = [];
    public List<CheckIn> CheckIns { get; init; } = [];
    public List<RecoveryEvent> Recovery { get; init; } = [];
}

public sealed record AuthSession(string UserId, string Email, string ProfileName);

public sealed record OperationResult(bool Succeeded, string? Error = null)
{
    public static OperationResult Ok() => new(true);
    public static OperationResult Fail(string error) => new(false, error);
}

public sealed record AuthResult(
    bool Succeeded,
    AuthSession? Session = null,
    bool RequiresEmailVerification = false,
    string? Error = null)
{
    public static AuthResult SignedIn(AuthSession session) => new(true, session);
    public static AuthResult VerificationRequired() => new(true, RequiresEmailVerification: true);
    public static AuthResult Fail(string error) => new(false, Error: error);
}
