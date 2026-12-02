namespace SocialStreakReminder.Data;

public interface IAuthService
{
    bool HasRecoveryToken { get; }
    void SetRecoveryToken(string accessToken);
    Task<AuthSession?> GetSessionAsync(CancellationToken ct = default);
    Task<AuthResult> SignInAsync(string email, string password, CancellationToken ct = default);
    Task<AuthResult> SignUpAsync(string name, string email, string password, CancellationToken ct = default);
    Task<AuthResult> CompleteSessionAsync(string accessToken, string? refreshToken, int expiresIn, CancellationToken ct = default);
    Task<OperationResult> ResendVerificationAsync(string email, CancellationToken ct = default);
    Task<OperationResult> SendPasswordResetAsync(string email, CancellationToken ct = default);
    Task<OperationResult> UpdatePasswordAsync(string token, string newPassword, CancellationToken ct = default);
    Task SignOutAsync(CancellationToken ct = default);
}
