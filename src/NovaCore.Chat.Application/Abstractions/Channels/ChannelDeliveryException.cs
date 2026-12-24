namespace NovaCore.Chat.Application.Abstractions.Channels;

/// <summary>
/// A channel refused or failed to deliver a message
/// </summary>
public class ChannelDeliveryException(
    ChannelFailureReason reason,
    int code,
    string message) : InvalidOperationException(message)
{
    /// <summary>Why the delivery failed</summary>
    public ChannelFailureReason Reason { get; } = reason;
    /// <summary>Code the channel gave, or the HTTP status when it gave none</summary>
    public int Code { get; } = code;
}
