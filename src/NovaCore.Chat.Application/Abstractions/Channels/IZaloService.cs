using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Channels;

/// <summary>
/// Zalo adapter, for flows that already know the channel is Zalo
/// </summary>
public interface IZaloService : IChannelMessenger
{
    /// <summary>
    /// Checks that an incoming event was signed by Zalo
    /// </summary>
    /// <param name="account">Account the event is addressed to</param>
    /// <param name="body">Raw request body</param>
    /// <param name="timestamp">Timestamp sent with the event</param>
    /// <param name="signature">Signature header</param>
    /// <returns>True when the signature matches</returns>
    bool IsValidSignature(
        ChannelAccount account,
        string body,
        string timestamp,
        string signature);
}
