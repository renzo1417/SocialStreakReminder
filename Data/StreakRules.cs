using System.Globalization;

namespace SocialStreakReminder.Data;

public static class StreakRules
{
    public static readonly string[] Platforms = ["Snapchat", "TikTok", "Instagram", "BeReal", "Duolingo"];
    public static readonly string[] TimeZones =
    [
        "UTC",
        "Asia/Manila",
        "Asia/Singapore",
        "Asia/Tokyo",
        "Australia/Sydney",
        "Europe/London",
        "Europe/Berlin",
        "America/New_York",
        "America/Chicago",
        "America/Los_Angeles"
    ];

    public static TimeZoneInfo Zone(string? id) =>
        !string.IsNullOrWhiteSpace(id) && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone)
            ? zone
            : TimeZoneInfo.Utc;

    public static DateOnly LocalDate(DateTimeOffset instant, string zoneId) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Zone(zoneId)).DateTime);

    public static DateTimeOffset NextMidnight(DateTimeOffset instant, string zoneId)
    {
        var zone = Zone(zoneId);
        var midnight = TimeZoneInfo.ConvertTime(instant, zone).Date.AddDays(1);
        return TimeZoneInfo.ConvertTimeToUtc(midnight, zone);
    }

    public static DateTimeOffset Deadline(ResetRule rule, DateTimeOffset now, string zoneId) =>
        rule == ResetRule.Rolling ? now.AddHours(24) : NextMidnight(now, zoneId);

    public static DateTimeOffset DeadlineAfterCheckIn(ResetRule rule, DateTimeOffset now, string zoneId) =>
        rule == ResetRule.Rolling ? now.AddHours(24) : NextMidnight(NextMidnight(now, zoneId), zoneId);

    public static bool CheckedInToday(Streak streak, DateTimeOffset now, string zoneId) =>
        streak.LastCheckInUtc is { } last && LocalDate(last, zoneId) == LocalDate(now, zoneId);

    public static StreakStatus Status(Streak streak, AppState state, DateTimeOffset now)
    {
        if (streak.DeadlineUtc <= now) return StreakStatus.Expired;
        if (streak.FrozenUntilUtc > now) return StreakStatus.Frozen;
        if (CheckedInToday(streak, now, state.TimeZoneId)) return StreakStatus.Done;

        var remaining = streak.DeadlineUtc - now;
        if (remaining.TotalMinutes <= state.Preferences.UrgentMinutes) return StreakStatus.Urgent;
        if (remaining.TotalMinutes <= state.Preferences.DueSoonMinutes) return StreakStatus.DueSoon;
        return StreakStatus.OnTrack;
    }

    public static string Label(StreakStatus status) => status switch
    {
        StreakStatus.DueSoon => "Due soon",
        StreakStatus.OnTrack => "On track",
        _ => status.ToString()
    };

    public static string Countdown(TimeSpan difference)
    {
        var minutes = Math.Max(0, (int)Math.Ceiling(difference.TotalMinutes));
        if (minutes >= 60)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{minutes / 60}h {minutes % 60:00}m");
        }

        return $"{minutes}m";
    }

    public static string RuleLabel(ResetRule rule) => rule == ResetRule.Rolling ? "Rolling 24 hours" : "Midnight reset";
}
