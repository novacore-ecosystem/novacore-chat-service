using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Persistence.Channels;

public interface IChannelAccountWriteService
{
    /// <summary>
    /// Saves a new account
    /// </summary>
    /// <param name="account">Account</param>
    Task AddAsync(
        ChannelAccount account,
        CancellationToken ct = default);

    /// <summary>
    /// Changes labels, signing secret and routing of an account
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="name">Name</param>
    /// <param name="appId">Application id</param>
    /// <param name="secretKey">Secret that signs events; blank keeps the current one</param>
    /// <param name="queueId">Queue for new conversations</param>
    /// <param name="isActive">Is active</param>
    Task UpdateAsync(
        Guid id,
        string name,
        string appId,
        string? secretKey,
        Guid? queueId,
        bool isActive,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the tokens of an account
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="accessToken">Token to send messages</param>
    /// <param name="refreshToken">Token that renews the access token</param>
    /// <param name="expiresAt">When the access token stops working</param>
    /// <param name="now">Current time</param>
    Task SetTokensAsync(
        Guid id,
        string accessToken,
        string? refreshToken,
        DateTimeOffset? expiresAt,
        DateTimeOffset now,
        CancellationToken ct = default);

    /// <summary>
    /// Marks an account as needing the tenant to authorize the app again
    /// </summary>
    /// <param name="id">Account id</param>
    Task RequireReauthorizationAsync(
        Guid id,
        CancellationToken ct = default);
}
