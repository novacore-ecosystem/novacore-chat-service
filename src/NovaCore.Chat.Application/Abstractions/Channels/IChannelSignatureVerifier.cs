using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Abstractions.Channels;

public interface IChannelSignatureVerifier
{
    /// <summary>
    /// Checks that an incoming event was signed by the platform
    /// </summary>
    /// <param name="account">Account the event is addressed to</param>
    /// <param name="body">Raw request body</param>
    /// <param name="timestamp">Timestamp sent with the event</param>
    /// <param name="signature">Signature header</param>
    /// <returns>True when the signature matches</returns>
    bool IsValid(
        ChannelAccount account,
        string body,
        string timestamp,
        string signature);
}
