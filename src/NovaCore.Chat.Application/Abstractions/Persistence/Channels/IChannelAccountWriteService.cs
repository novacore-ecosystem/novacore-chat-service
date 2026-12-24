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
    /// Changes labels, credentials and routing of an account
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="name">Name</param>
    /// <param name="appId">Application id</param>
    /// <param name="secretKey">Secret that signs events</param>
    /// <param name="accessToken">Token to send messages</param>
    /// <param name="queueId">Queue for new conversations</param>
    /// <param name="isActive">Is active</param>
    Task UpdateAsync(
        Guid id,
        string name,
        string appId,
        string secretKey,
        string accessToken,
        Guid? queueId,
        bool isActive,
        CancellationToken ct = default);
}
