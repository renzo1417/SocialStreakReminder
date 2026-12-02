namespace SocialStreakReminder.Data;

public interface IStreakRepository
{
    Task<AppState> LoadStateAsync(string userId, CancellationToken ct = default);
    Task<OperationResult> SaveProfileAsync(string userId, string name, string email, CancellationToken ct = default);
    Task<OperationResult> SaveTimeZoneAsync(string userId, string timeZoneId, IReadOnlyList<Streak> updatedStreaks, CancellationToken ct = default);
    Task<OperationResult> SavePreferencesAsync(string userId, ReminderPreferences preferences, CancellationToken ct = default);
    Task<OperationResult> SaveStreakAsync(string userId, Streak streak, bool isNew, CancellationToken ct = default);
    Task<OperationResult> DeleteStreakAsync(string userId, string streakId, CancellationToken ct = default);
    Task<OperationResult> RecordCheckInAsync(string userId, Streak updatedStreak, CheckIn checkIn, CancellationToken ct = default);
    Task<OperationResult> UndoCheckInAsync(string userId, Streak restoredStreak, string checkInId, CancellationToken ct = default);
    Task<OperationResult> SaveBalancesAsync(string userId, string streakId, int freezes, int restores, CancellationToken ct = default);
    Task<OperationResult> RecordRecoveryAsync(string userId, Streak updatedStreak, IReadOnlyList<RecoveryEvent> newEvents, CancellationToken ct = default);
}
