using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Persistence.Channels;

public interface IChannelAccountReadService
{
    /// <summary>
    /// Reads an active account by its id on the platform
    /// </summary>
    /// <param name="channel">Messaging platform</param>
    /// <param name="externalId">Id on the platform</param>
    /// <returns>The account, or null</returns>
    Task<ChannelAccount?> FindActiveAsync(
        ContactChannel channel,
        string externalId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the active account of a platform
    /// </summary>
    /// <param name="channel">Messaging platform</param>
    /// <returns>The account, or null</returns>
    Task<ChannelAccount?> FindActiveByChannelAsync(
        ContactChannel channel,
        CancellationToken ct = default);

    /// <summary>
    /// Reads an account by its id
    /// </summary>
    /// <param name="id">Account id</param>
    /// <returns>The account, or null</returns>
    Task<ChannelAccount?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Lists all accounts
    /// </summary>
    /// <returns>A collection of accounts</returns>
    Task<IReadOnlyList<ChannelAccount>> ListAsync(CancellationToken ct = default);
}
