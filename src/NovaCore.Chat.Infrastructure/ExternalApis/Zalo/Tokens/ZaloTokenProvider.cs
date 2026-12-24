using System.Collections.Concurrent;

using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.Caching.Locking;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;

using Refit;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Tokens;

/// <summary>
/// Gives the usable access token of an account and renews it before or after it stops working
/// </summary>
/// <remarks>
/// The token state is read from a short-lived cache first and from the database otherwise.
/// A renewal runs under a lock and rereads the database, so only one caller spends the single-use refresh token.
/// The lock is shared between instances when a distributed lock is configured, and per instance otherwise.
/// When Zalo refuses the renewal the account is marked as needing authorization again
/// </remarks>
public sealed class ZaloTokenProvider(
    IZaloOAuthApi oauth,
    IChannelAccountReadService accountReadService,
    IChannelAccountWriteService accountWriteService,
    ISecretProtector protector,
    TimeProvider timeProvider,
    ZaloOptions options,
    ILogger<ZaloTokenProvider> logger,
    ICacheService? cache = null,
    IDistributedLockProvider? lockProvider = null)
{
    private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> _localLocks = new();

    /// <summary>
    /// Gets the access token to call Zalo with, renewing it first when it is about to expire
    /// </summary>
    /// <param name="account">Account to call for</param>
    /// <returns>The readable access token</returns>
    public async Task<string> GetAccessTokenAsync(
        ChannelAccount account,
        CancellationToken ct = default)
    {
        var state = await ReadStateAsync(account, ct);
        if (state.NeedsReauthorization)
            throw NeedsReauthorizationError();

        var isDue = state.IsDue(timeProvider.GetUtcNow(), options.TokenRenewMargin);
        if (!isDue) return protector.Unprotect(state.AccessToken);

        return await RenewAsync(
            account.Id,
            null,
            ct);
    }

    /// <summary>
    /// Renews the access token of an account
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="rejectedToken">Token Zalo refused; when another caller already replaced it, the new one is returned without renewing</param>
    /// <returns>The readable access token</returns>
    public async Task<string> RenewAsync(
        Guid accountId,
        string? rejectedToken,
        CancellationToken ct = default)
    {
        await using var held = await AcquireAsync(accountId, ct);

        var account = await accountReadService.FindAsync(accountId, ct)
            ?? throw new ZaloApiException(ZaloErrorCodes.TokenInvalid, "The channel account no longer exists.");
        var state = ZaloTokenState.From(account);
        if (state.NeedsReauthorization)
            throw NeedsReauthorizationError();

        var current = protector.Unprotect(state.AccessToken);
        var isReplaced = rejectedToken is not null && current != rejectedToken;
        var isFresh = rejectedToken is null && !state.IsDue(timeProvider.GetUtcNow(), options.TokenRenewMargin);
        if (isReplaced || isFresh)
        {
            await CacheAsync(accountId, state, ct);

            return current;
        }

        if (state.RefreshToken.Length == 0)
        {
            await RequireReauthorizationAsync(accountId, ct);

            throw NeedsReauthorizationError();
        }

        return await RefreshAsync(account, state, ct);
    }

    private async Task<string> RefreshAsync(
        ChannelAccount account,
        ZaloTokenState state,
        CancellationToken ct)
    {
        var form = new Dictionary<string, string>
        {
            ["refresh_token"] = protector.Unprotect(state.RefreshToken),
            ["app_id"] = account.AppId,
            ["grant_type"] = ZaloConstants.RefreshGrantType,
        };

        Models.ZaloTokenAnswer answer;
        try
        {
            answer = await oauth.RefreshAsync(
                protector.Unprotect(account.SecretKey),
                form,
                ct);
        }
        catch (ApiException ex)
        {
            // Transport trouble is not a refusal; the account stays usable for a retry
            throw new ZaloApiException(
                (int)ex.StatusCode,
                $"Zalo token API answered with status {(int)ex.StatusCode}.");
        }

        var isRefused = string.IsNullOrWhiteSpace(answer.AccessToken) || string.IsNullOrWhiteSpace(answer.RefreshToken);
        if (isRefused)
        {
            logger.LogWarning("Zalo refused to renew the token of account {AccountId}. Error: {Error} {Name} {Reason}",
                account.Id,
                answer.Error,
                answer.ErrorName,
                answer.ErrorReason);
            await RequireReauthorizationAsync(account.Id, ct);

            throw NeedsReauthorizationError();
        }

        var now = timeProvider.GetUtcNow();
        var seconds = answer.ExpiresInSeconds ?? (long)ZaloConstants.AccessTokenLifetime.TotalSeconds;
        var expiresAt = now.AddSeconds(seconds);
        var accessToken = protector.Protect(answer.AccessToken!);
        var refreshToken = protector.Protect(answer.RefreshToken!);
        await accountWriteService.SetTokensAsync(
            account.Id,
            accessToken,
            refreshToken,
            expiresAt,
            now,
            ct);

        await CacheAsync(
            account.Id,
            new ZaloTokenState(
                accessToken,
                refreshToken,
                expiresAt,
                false),
            ct);
        logger.LogInformation("Zalo token of account {AccountId} renewed, valid until {ExpiresAt}",
            account.Id,
            expiresAt);

        return answer.AccessToken!;
    }

    private async Task<ZaloTokenState> ReadStateAsync(
        ChannelAccount account,
        CancellationToken ct)
    {
        if (cache is null) return ZaloTokenState.From(account);

        var cached = await cache.GetAsync<ZaloTokenState>(CacheKey(account.Id), ct);

        return cached ?? ZaloTokenState.From(account);
    }

    private async Task CacheAsync(
        Guid accountId,
        ZaloTokenState state,
        CancellationToken ct)
    {
        if (cache is null) return;

        await cache.SetAsync(
            CacheKey(accountId),
            state,
            options.TokenCacheTtl,
            ct);
    }

    private async Task RequireReauthorizationAsync(
        Guid accountId,
        CancellationToken ct)
    {
        await accountWriteService.RequireReauthorizationAsync(accountId, ct);
        if (cache is not null)
            await cache.RemoveAsync(CacheKey(accountId), ct);
    }

    private async Task<IAsyncDisposable> AcquireAsync(
        Guid accountId,
        CancellationToken ct)
    {
        if (lockProvider is not null)
        {
            var distributed = await lockProvider.AcquireAsync(
                $"channel-token:{accountId}",
                TimeSpan.FromSeconds(30),
                options.TokenLockTimeout,
                ct);

            return distributed
                ?? throw new ZaloApiException(
                    ZaloErrorCodes.RateLimited,
                    "Another instance is renewing the token of this account.");
        }

        var semaphore = _localLocks.GetOrAdd(accountId, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(ct);

        return new LocalLock(semaphore);
    }

    private static string CacheKey(Guid accountId) => $"channel-accounts:zalo-token:{accountId}";

    private static ZaloApiException NeedsReauthorizationError()
    {
        return new ZaloApiException(
            ZaloErrorCodes.TokenInvalid,
            "The Zalo account must be authorized again; its tokens cannot be renewed.");
    }

    private sealed class LocalLock(SemaphoreSlim semaphore) : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            semaphore.Release();

            return ValueTask.CompletedTask;
        }
    }
}
