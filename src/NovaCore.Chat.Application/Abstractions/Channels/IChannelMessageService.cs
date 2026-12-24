using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Channels;

/// <summary>
/// Messaging entry for flows that serve many channels
/// </summary>
/// <remarks>
/// Picks the adapter of the account's channel, so callers never branch on the channel
/// </remarks>
public interface IChannelMessageService
{
    /// <summary>
    /// Sends a text message to a customer through the channel of the account
    /// </summary>
    /// <param name="account">Account to send from</param>
    /// <param name="externalUserId">Id of the customer on the channel</param>
    /// <param name="text">Message text</param>
    /// <returns>Id the channel gave the message, or null when it gave none</returns>
    Task<string?> SendTextAsync(
        ChannelAccount account,
        string externalUserId,
        string text,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the profile of a customer known to the account
    /// </summary>
    /// <param name="account">Account the customer wrote to</param>
    /// <param name="externalUserId">Id of the customer on the channel</param>
    /// <returns>The profile, or null when the channel does not know the customer</returns>
    Task<ChannelUserProfile?> GetUserProfileAsync(
        ChannelAccount account,
        string externalUserId,
        CancellationToken ct = default);
}
