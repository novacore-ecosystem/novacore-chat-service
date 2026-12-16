namespace NovaCore.Chat.Application.Features.Messages.Commands.RecallMessage;

public sealed class RecallMessageHandler(
    IConversationReadService conversationReadService,
    IMessageReadService messageReadService,
    IMessageWriteService messageWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    ChatPolicy policy) : ICommandHandler<RecallMessageCommand>
{
    public async Task Handle(
        RecallMessageCommand request,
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
        if (message.SenderId != actor.Id)
            throw new ForbiddenException("Only the sender can recall a message.");

        await messageWriteService.RecallAsync(
            request.Id,
            actor.Id,
            policy.RecallWindow,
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
