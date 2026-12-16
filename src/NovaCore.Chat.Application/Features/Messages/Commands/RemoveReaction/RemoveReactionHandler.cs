namespace NovaCore.Chat.Application.Features.Messages.Commands.RemoveReaction;

public sealed class RemoveReactionHandler(
    IConversationReadService conversationReadService,
    IMessageReadService messageReadService,
    IMessageWriteService messageWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<RemoveReactionCommand>
{
    public async Task Handle(
        RemoveReactionCommand request,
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

        await messageWriteService.RemoveReactionAsync(
            request.Id,
            actor.Id,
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
