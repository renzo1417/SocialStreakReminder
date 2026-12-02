using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace SocialStreakReminder.Data.Supabase;

public sealed class SupabaseSessionManager(
    ProtectedLocalStorage storage,
    IHttpClientFactory httpClientFactory,
    TimeProvider clock)
{
    private const string StorageKey = "ssr.supabase.session";
    private readonly SemaphoreSlim _lock = new(1, 1);
    private StoredSupabaseSession? _current;
    private bool _loaded;
    private string? _recoveryToken;

    public bool HasRecoveryToken => !string.IsNullOrWhiteSpace(_recoveryToken);

    public void SetRecoveryToken(string accessToken) => _recoveryToken = accessToken.Trim();

    internal string? GetRecoveryToken() => _recoveryToken;

    public async Task<AuthSession?> GetSessionAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            await EnsureLoadedLockedAsync();
            if (_current is null) return null;

            if (NeedsRefresh(_current))
            {
                await RefreshLockedAsync(ct);
                if (_current is null) return null;
            }

            return ToAuthSession(_current);
        }
        finally
        {
            _lock.Release();
        }
    }

    internal async Task<string?> GetAccessTokenAsync(bool forceRefresh = false, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            await EnsureLoadedLockedAsync();
            if (_current is null) return null;

            if (forceRefresh || NeedsRefresh(_current))
            {
                var refreshed = await RefreshLockedAsync(ct);
                if (!refreshed) return null;
            }

            return _current?.AccessToken;
        }
        finally
        {
            _lock.Release();
        }
    }

    internal async Task SaveAsync(StoredSupabaseSession session, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            _current = session;
            _loaded = true;
            await PersistLockedAsync(session);
        }
        finally
        {
            _lock.Release();
        }
    }

    internal async Task UpdateIdentityAsync(string profileName, string email, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            if (_current is null) return;
            _current = _current with { ProfileName = profileName, Email = email };
            await PersistLockedAsync(_current);
        }
        finally
        {
            _lock.Release();
        }
    }

    internal async Task ClearAsync()
    {
        await _lock.WaitAsync();
        try
        {
            _current = null;
            _loaded = true;
            _recoveryToken = null;
            await DeletePersistedLockedAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    private bool NeedsRefresh(StoredSupabaseSession session) =>
        session.ExpiresAtUtc <= clock.GetUtcNow().AddSeconds(60);

    private async Task EnsureLoadedLockedAsync()
    {
        if (_loaded) return;

        try
        {
            var result = await storage.GetAsync<StoredSupabaseSession>(StorageKey);
            _current = result.Success ? result.Value : null;
            _loaded = true;
        }
        catch (Exception ex) when (ex is InvalidOperationException or JSDisconnectedException)
        {
            // Prerendering or disconnected circuit: leave _loaded = false so interactive render can load it.
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException)
        {
            _current = null;
            _loaded = true;
            await DeletePersistedLockedAsync();
        }
    }

    private async Task<bool> RefreshLockedAsync(CancellationToken ct)
    {
        if (_current is null || string.IsNullOrWhiteSpace(_current.RefreshToken))
        {
            _current = null;
            await DeletePersistedLockedAsync();
            return false;
        }

        try
        {
            var client = httpClientFactory.CreateClient("Supabase");
            using var response = await client.PostAsJsonAsync(
                "auth/v1/token?grant_type=refresh_token",
                new { refresh_token = _current.RefreshToken },
                SupabaseJson.Options,
                ct);

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized)
                {
                    _current = null;
                    await DeletePersistedLockedAsync();
                }
                return false;
            }

            var payload = await response.Content.ReadFromJsonAsync<SupabaseAuthResponse>(SupabaseJson.Options, ct);
            if (payload is null || string.IsNullOrWhiteSpace(payload.AccessToken))
            {
                _current = null;
                await DeletePersistedLockedAsync();
                return false;
            }

            var user = payload.EffectiveUser;
            var expiresIn = payload.ExpiresIn > 0 ? payload.ExpiresIn : 3600;
            var profileName = user?.UserMetadata?.FullName ?? user?.UserMetadata?.Name ?? _current.ProfileName;

            _current = new StoredSupabaseSession(
                payload.AccessToken,
                string.IsNullOrWhiteSpace(payload.RefreshToken) ? _current.RefreshToken : payload.RefreshToken,
                clock.GetUtcNow().AddSeconds(expiresIn),
                !string.IsNullOrWhiteSpace(user?.Id) ? user.Id : _current.UserId,
                !string.IsNullOrWhiteSpace(user?.Email) ? user.Email : _current.Email,
                profileName);

            await PersistLockedAsync(_current);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return false;
        }
    }

    private async Task PersistLockedAsync(StoredSupabaseSession session)
    {
        try
        {
            await storage.SetAsync(StorageKey, session);
        }
        catch (Exception ex) when (ex is InvalidOperationException or JSDisconnectedException)
        {
        }
    }

    private async Task DeletePersistedLockedAsync()
    {
        try
        {
            await storage.DeleteAsync(StorageKey);
        }
        catch (Exception ex) when (ex is InvalidOperationException or JSDisconnectedException)
        {
        }
    }

    private static AuthSession ToAuthSession(StoredSupabaseSession stored) =>
        new(stored.UserId, stored.Email, stored.ProfileName);
}
