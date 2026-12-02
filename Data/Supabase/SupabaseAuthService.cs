using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;

namespace SocialStreakReminder.Data.Supabase;

public sealed class SupabaseAuthService(
    IHttpClientFactory httpClientFactory,
    SupabaseSessionManager sessions,
    NavigationManager navigation,
    TimeProvider clock) : IAuthService
{
    public bool HasRecoveryToken => sessions.HasRecoveryToken;

    public void SetRecoveryToken(string accessToken) => sessions.SetRecoveryToken(accessToken);

    public Task<AuthSession?> GetSessionAsync(CancellationToken ct = default) =>
        sessions.GetSessionAsync(ct);

    public async Task<AuthResult> SignInAsync(string email, string password, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("Supabase");
        using var response = await client.PostAsJsonAsync(
            "auth/v1/token?grant_type=password",
            new { email, password },
            SupabaseJson.Options,
            ct);

        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return AuthResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, "The email or password is incorrect."));

        var payload = System.Text.Json.JsonSerializer.Deserialize<SupabaseAuthResponse>(body, SupabaseJson.Options);
        var user = payload?.EffectiveUser;
        if (payload is null || string.IsNullOrWhiteSpace(payload.AccessToken) || user is null || string.IsNullOrWhiteSpace(user.Id))
            return AuthResult.Fail("Could not complete sign-in. Try again.");

        var stored = ToStoredSession(payload.AccessToken, payload.RefreshToken, payload.ExpiresIn, user);
        await sessions.SaveAsync(stored, ct);
        return AuthResult.SignedIn(new AuthSession(stored.UserId, stored.Email, stored.ProfileName));
    }

    public async Task<AuthResult> SignUpAsync(string name, string email, string password, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("Supabase");
        var redirect = BuildRedirectQuery("/auth/callback");
        using var response = await client.PostAsJsonAsync(
            $"auth/v1/signup{redirect}",
            new
            {
                email,
                password,
                data = new { full_name = name }
            },
            SupabaseJson.Options,
            ct);

        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return AuthResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, "Could not create your account."));

        var payload = System.Text.Json.JsonSerializer.Deserialize<SupabaseAuthResponse>(body, SupabaseJson.Options);
        var user = payload?.EffectiveUser;

        if (!string.IsNullOrWhiteSpace(payload?.AccessToken) && user is not null && !string.IsNullOrWhiteSpace(user.Id))
        {
            var stored = ToStoredSession(payload.AccessToken, payload.RefreshToken, payload.ExpiresIn, user, name);
            await sessions.SaveAsync(stored, ct);
            return AuthResult.SignedIn(new AuthSession(stored.UserId, stored.Email, stored.ProfileName));
        }

        // GoTrue returns an empty identities array when email confirmation is enabled and the email is already registered.
        if (user?.Identities is { Count: 0 })
            return AuthResult.Fail("An account with this email already exists. Try signing in.");

        return AuthResult.VerificationRequired();
    }

    public async Task<AuthResult> CompleteSessionAsync(string accessToken, string? refreshToken, int expiresIn, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            return AuthResult.Fail("Verification link is missing an access token.");

        var client = httpClientFactory.CreateClient("Supabase");
        using var request = new HttpRequestMessage(HttpMethod.Get, "auth/v1/user");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            return AuthResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, "This verification link is invalid or has expired."));

        var user = System.Text.Json.JsonSerializer.Deserialize<SupabaseUserDto>(body, SupabaseJson.Options);
        if (user is null || string.IsNullOrWhiteSpace(user.Id))
            return AuthResult.Fail("Could not load your account details.");

        var stored = ToStoredSession(accessToken, refreshToken, expiresIn, user);
        await sessions.SaveAsync(stored, ct);
        return AuthResult.SignedIn(new AuthSession(stored.UserId, stored.Email, stored.ProfileName));
    }

    public async Task<OperationResult> ResendVerificationAsync(string email, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("Supabase");
        var redirect = BuildRedirectQuery("/auth/callback");
        using var response = await client.PostAsJsonAsync(
            $"auth/v1/resend{redirect}",
            new { type = "signup", email },
            SupabaseJson.Options,
            ct);

        if (response.IsSuccessStatusCode) return OperationResult.Ok();

        var body = await response.Content.ReadAsStringAsync(ct);
        return OperationResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, "Could not resend the verification email."));
    }

    public async Task<OperationResult> SendPasswordResetAsync(string email, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("Supabase");
        var redirect = BuildRedirectQuery("/auth/reset");
        using var response = await client.PostAsJsonAsync(
            $"auth/v1/recover{redirect}",
            new { email },
            SupabaseJson.Options,
            ct);

        if (response.IsSuccessStatusCode) return OperationResult.Ok();

        var body = await response.Content.ReadAsStringAsync(ct);
        return OperationResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, "Could not send a password reset link."));
    }

    public async Task<OperationResult> UpdatePasswordAsync(string token, string newPassword, CancellationToken ct = default)
    {
        var bearer = sessions.GetRecoveryToken();
        if (string.IsNullOrWhiteSpace(bearer)) bearer = token;
        if (string.IsNullOrWhiteSpace(bearer))
            return OperationResult.Fail("This password reset link has expired. Request a new one.");

        var client = httpClientFactory.CreateClient("Supabase");
        using var request = new HttpRequestMessage(HttpMethod.Put, "auth/v1/user")
        {
            Content = JsonContent.Create(new { password = newPassword }, options: SupabaseJson.Options)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);

        using var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            return OperationResult.Fail(SupabaseErrorParser.Format(body, response.StatusCode, "Could not update your password."));
        }

        await sessions.ClearAsync();
        return OperationResult.Ok();
    }

    public async Task SignOutAsync(CancellationToken ct = default)
    {
        try
        {
            var token = await sessions.GetAccessTokenAsync(false, ct);
            if (!string.IsNullOrWhiteSpace(token))
            {
                var client = httpClientFactory.CreateClient("Supabase");
                using var request = new HttpRequestMessage(HttpMethod.Post, "auth/v1/logout");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                using var _ = await client.SendAsync(request, ct);
            }
        }
        catch
        {
        }

        await sessions.ClearAsync();
    }

    private StoredSupabaseSession ToStoredSession(
        string accessToken,
        string? refreshToken,
        int expiresIn,
        SupabaseUserDto user,
        string? fallbackName = null)
    {
        var name = user.UserMetadata?.FullName;
        if (string.IsNullOrWhiteSpace(name)) name = user.UserMetadata?.Name;
        if (string.IsNullOrWhiteSpace(name)) name = fallbackName ?? "";

        var ttl = expiresIn > 0 ? expiresIn : 3600;
        return new StoredSupabaseSession(
            accessToken,
            refreshToken ?? "",
            clock.GetUtcNow().AddSeconds(ttl),
            user.Id,
            user.Email ?? "",
            name.Trim());
    }

    private string BuildRedirectQuery(string path)
    {
        try
        {
            var origin = navigation.BaseUri.TrimEnd('/');
            if (string.IsNullOrWhiteSpace(origin)) return "";
            return $"?redirect_to={Uri.EscapeDataString(origin + path)}";
        }
        catch
        {
            return "";
        }
    }
}
