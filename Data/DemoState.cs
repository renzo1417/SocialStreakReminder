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
    public string Name { get; init; } = "";
    public string Platform { get; init; } = "Snapchat";
    public int Count { get; init; }
    public ResetRule Rule { get; init; }
    public DateTimeOffset DeadlineUtc { get; init; }
    public DateTimeOffset? LastCheckInUtc { get; init; }
    public DateTimeOffset? FrozenUntilUtc { get; init; }
    public int Freezes { get; init; }
    public int Restores { get; init; }
}

public sealed record CheckIn(string StreakId, DateTimeOffset AtUtc, int Count, Streak? Before = null);
public sealed record RecoveryEvent(string Id, string StreakId, RecoveryKind Kind, DateTimeOffset AtUtc, int Remaining);
public sealed record ReminderEntry(Streak Streak, ReminderTier Tier, TimeSpan Remaining, DateTimeOffset TriggerAtUtc);

public sealed class DemoState
{
    public string ProfileName { get; set; } = "Mika Santos";
    public string Email { get; set; } = "mika@example.com";
    public string TimeZoneId { get; set; } = "Asia/Manila";
    public ReminderPreferences Preferences { get; set; } = new();
    public List<Streak> Streaks { get; init; } = [];
    public List<CheckIn> CheckIns { get; init; } = [];
    public List<RecoveryEvent> Recovery { get; init; } = [];
}
