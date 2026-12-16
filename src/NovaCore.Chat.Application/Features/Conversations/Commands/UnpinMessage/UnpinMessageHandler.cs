namespace NovaCore.Chat.Application.Features.Conversations.Commands.UnpinMessage;

public sealed class UnpinMessageHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<UnpinMessageCommand>
{
    public async Task Handle(
        UnpinMessageCommand request,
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

        var changed = await conversationWriteService.UnpinAsync(
            request.Id,
            request.MessageId,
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
