using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Tokens;

/// <summary>
/// What is needed to decide whether the access token of an account can be used
/// </summary>
/// <remarks>
/// Tokens stay protected, exactly as stored, so the cache never holds a readable token
/// </remarks>
public sealed record ZaloTokenState(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset? ExpiresAt,
    bool NeedsReauthorization)
{
    public static ZaloTokenState From(ChannelAccount account) => new(
        account.AccessToken,
        account.RefreshToken,
        account.AccessTokenExpiresAt,
        account.NeedsReauthorization);

    /// <summary>
    /// Tells whether the access token should be renewed now
    /// </summary>
    /// <param name="now">Current time</param>
    /// <param name="margin">How long before expiry to renew</param>
    /// <returns>True when a refresh token exists and the access token is expired or about to expire</returns>
    public bool IsDue(
        DateTimeOffset now,
        TimeSpan margin)
    {
        var canRenew = RefreshToken.Length > 0 && !NeedsReauthorization;
        var isExpiring = ExpiresAt is null || ExpiresAt - now <= margin;

        return canRenew && isExpiring;
    }
}
