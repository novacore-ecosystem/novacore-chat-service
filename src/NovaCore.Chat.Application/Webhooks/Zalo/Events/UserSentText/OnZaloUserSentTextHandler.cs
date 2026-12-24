using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelMessage;

namespace NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSentText;

public sealed class OnZaloUserSentTextHandler(
    ISender sender) : INotificationHandler<OnZaloUserSentTextEvent>
{
    public async Task Handle(
        OnZaloUserSentTextEvent notification,
        CancellationToken ct = default)
    {
        var command = new ReceiveChannelMessageCommand(
            ContactChannel.Zalo,
            notification.AccountId,
            notification.SenderId,
            notification.SenderName,
            notification.MessageId,
            notification.Text);
        await sender.Send(command, ct);
    }
}
