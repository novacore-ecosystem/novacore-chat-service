namespace NovaCore.Chat.Application.Features.Conversations.Commands.PinMessage;

public sealed class PinMessageHandler(
    IMessageReadService messageReadService,
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<PinMessageCommand>
{
    public async Task Handle(
        PinMessageCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        if (conversation.Type == ConversationType.Group)
            ConversationAccess.EnsureAllowed(
                conversation,
                actor,
                GroupAction.PinMessage);
        else
            ConversationAccess.EnsureMember(conversation, actor);

        var message = await messageReadService.FindAsync(request.MessageId, ct);
        if (message?.ConversationId != request.Id || message.Status != MessageStatus.Active)
            throw new NotFoundException(nameof(Message), request.MessageId);

        var changed = await conversationWriteService.PinAsync(
            request.Id,
            request.MessageId,
            actor.Id,
            ct);

        var recipients = ConversationAccess.ActiveIds(changed);
        var payload = new ConversationRefDto(changed.Id);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.ConversationChanged,
            payload,
            ct);
    }
}
