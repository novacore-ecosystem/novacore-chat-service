namespace NovaCore.Chat.Application.Features.Messages.Commands.HideMessage;

public sealed class HideMessageHandler(
    IConversationReadService conversationReadService,
    IMessageReadService messageReadService,
    IMessageWriteService messageWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<HideMessageCommand>
{
    public async Task Handle(
        HideMessageCommand request,
        CancellationToken ct = default)
    {
        var message = await messageReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Message), request.Id);
        var conversation = await conversationReadService.FindAsync(
            message.ConversationId,
            ct)
            ?? throw new NotFoundException(nameof(Message), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);

        await messageWriteService.HideAsync(
            request.Id,
            actor.Id,
            ct);

        var payload = new HiddenMessageDto(message.ConversationId, message.Id);
        await notifier.NotifyAsync(
            [actor.Id],
            ChatEvents.MessageHidden,
            payload,
            ct);
    }
}
