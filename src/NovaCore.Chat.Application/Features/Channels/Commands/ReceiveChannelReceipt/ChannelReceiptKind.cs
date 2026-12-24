namespace NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;

public enum ChannelReceiptKind
{
    /// <summary>The message reached the customer's device</summary>
    Delivered = 1,
    /// <summary>The customer read the message</summary>
    Read = 2,
}
