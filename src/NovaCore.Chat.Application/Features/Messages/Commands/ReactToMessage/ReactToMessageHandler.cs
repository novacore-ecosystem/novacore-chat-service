namespace NovaCore.Chat.Application.Features.Messages.Commands.ReactToMessage;

public sealed class ReactToMessageHandler(
    IConversationReadService conversationReadService,
    IMessageReadService messageReadService,
    IMessageWriteService messageWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<ReactToMessageCommand>
{
    public async Task Handle(
        ReactToMessageCommand request,
        CancellationToken ct = default)
    {
        var message = await messageReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Message), request.Id);
        var conversation = await conversationReadService.FindAsync(
            message.ConversationId,
            ct)
            ?? throw new NotFoundException(nameof(Message), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);
        conversation.EnsureNotClosed();

        await messageWriteService.ReactAsync(
            request.Id,
            actor.Id,
            request.Type,
            ct);

        var changed = await messageReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Message), request.Id);
        var recipients = ConversationAccess.ActiveIds(conversation);
        var dto = MessageDto.From(changed);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.MessageChanged,
            dto,
            ct);
    }
}
