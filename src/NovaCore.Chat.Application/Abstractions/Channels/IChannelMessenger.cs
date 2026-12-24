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
    /// <returns>Id the channel gave the message, or null when it gave none</returns>
    /// <remarks>
    /// Throws a delivery exception when the channel refuses the message
    /// </remarks>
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
