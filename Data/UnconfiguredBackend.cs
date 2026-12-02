namespace SocialStreakReminder.Data;

internal static class BackendMessages
{
    internal const string NotConfigured = "Database backend is not configured yet. Connect Supabase to enable accounts and data persistence.";
}

public sealed class UnconfiguredAuthService : IAuthService
{
    public bool HasRecoveryToken => false;

    public void SetRecoveryToken(string accessToken) { }

    public Task<AuthSession?> GetSessionAsync(CancellationToken ct = default) =>
        Task.FromResult<AuthSession?>(null);

    public Task<AuthResult> SignInAsync(string email, string password, CancellationToken ct = default) =>
        Task.FromResult(AuthResult.Fail(BackendMessages.NotConfigured));

    public Task<AuthResult> SignUpAsync(string name, string email, string password, CancellationToken ct = default) =>
        Task.FromResult(AuthResult.Fail(BackendMessages.NotConfigured));

    public Task<AuthResult> CompleteSessionAsync(string accessToken, string? refreshToken, int expiresIn, CancellationToken ct = default) =>
        Task.FromResult(AuthResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> ResendVerificationAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> SendPasswordResetAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> UpdatePasswordAsync(string token, string newPassword, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task SignOutAsync(CancellationToken ct = default) => Task.CompletedTask;
}

public sealed class UnconfiguredStreakRepository : IStreakRepository
{
    public Task<AppState> LoadStateAsync(string userId, CancellationToken ct = default) =>
        throw new InvalidOperationException(BackendMessages.NotConfigured);

    public Task<OperationResult> SaveProfileAsync(string userId, string name, string email, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> SaveTimeZoneAsync(string userId, string timeZoneId, IReadOnlyList<Streak> updatedStreaks, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> SavePreferencesAsync(string userId, ReminderPreferences preferences, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> SaveStreakAsync(string userId, Streak streak, bool isNew, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> DeleteStreakAsync(string userId, string streakId, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> RecordCheckInAsync(string userId, Streak updatedStreak, CheckIn checkIn, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> UndoCheckInAsync(string userId, Streak restoredStreak, string checkInId, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> SaveBalancesAsync(string userId, string streakId, int freezes, int restores, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));

    public Task<OperationResult> RecordRecoveryAsync(string userId, Streak updatedStreak, IReadOnlyList<RecoveryEvent> newEvents, CancellationToken ct = default) =>
        Task.FromResult(OperationResult.Fail(BackendMessages.NotConfigured));
}
