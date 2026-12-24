using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Channels;

/// <summary>
/// Messaging standard every channel adapter supports
/// </summary>
/// <remarks>
/// Each channel has one adapter; a channel with extra functions extends this contract with its own interface
/// </remarks>
public interface IChannelMessenger
{
    /// <summary>Channel the adapter serves</summary>
    ContactChannel Channel { get; }

    /// <summary>
    /// Sends a text message to a customer through the account of the channel
    /// </summary>
    /// <param name="account">Account to send from</param>
    /// <param name="externalUserId">Id of the customer on the channel</param>
    /// <param name="text">Message text</param>
    /// <remarks>
    /// Throws when the channel refuses the message
    /// </remarks>
    Task SendTextAsync(
        ChannelAccount account,
        string externalUserId,
        string text,
        CancellationToken ct = default);
}
