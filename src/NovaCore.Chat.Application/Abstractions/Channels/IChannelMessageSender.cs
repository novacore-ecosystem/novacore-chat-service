using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Channels;

public interface IChannelMessageSender
{
    /// <summary>
    /// Sends a text message to a customer through the account of a messaging platform
    /// </summary>
    /// <param name="account">Account to send from</param>
    /// <param name="externalUserId">Id of the customer on the platform</param>
    /// <param name="text">Message text</param>
    /// <remarks>
    /// Throws when the platform refuses the message
    /// </remarks>
    Task SendTextAsync(
        ChannelAccount account,
        string externalUserId,
        string text,
        CancellationToken ct = default);
}
