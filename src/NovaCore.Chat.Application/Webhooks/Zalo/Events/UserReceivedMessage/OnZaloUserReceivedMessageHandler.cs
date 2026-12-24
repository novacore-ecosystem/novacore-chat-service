using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;

namespace NovaCore.Chat.Application.Webhooks.Zalo.Events.UserReceivedMessage;

public sealed class OnZaloUserReceivedMessageHandler(
    ISender sender) : INotificationHandler<OnZaloUserReceivedMessageEvent>
{
    public async Task Handle(
        OnZaloUserReceivedMessageEvent notification,
        CancellationToken ct = default)
    {
        var command = new ReceiveChannelReceiptCommand(
            ContactChannel.Zalo,
            notification.UserId,
            [notification.MessageId],
            ChannelReceiptKind.Delivered);
        await sender.Send(command, ct);
    }
}
