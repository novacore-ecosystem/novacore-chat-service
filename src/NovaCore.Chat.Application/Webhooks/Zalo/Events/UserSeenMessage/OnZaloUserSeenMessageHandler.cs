using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;

namespace NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSeenMessage;

public sealed class OnZaloUserSeenMessageHandler(
    ISender sender) : INotificationHandler<OnZaloUserSeenMessageEvent>
{
    public async Task Handle(
        OnZaloUserSeenMessageEvent notification,
        CancellationToken ct = default)
    {
        var command = new ReceiveChannelReceiptCommand(
            ContactChannel.Zalo,
            notification.UserId,
            notification.MessageIds,
            ChannelReceiptKind.Read);
        await sender.Send(command, ct);
    }
}
