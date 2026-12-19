namespace NovaCore.Chat.Application.Features.Conversations.Commands.MarkDelivered;

public sealed class MarkDeliveredHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<MarkDeliveredCommand>
{
    public async Task Handle(
        MarkDeliveredCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);

        var changed = await conversationWriteService.MarkDeliveredAsync(
            request.Id,
            actor.Id,
            request.Sequence,
            ct);

        var participant = ConversationAccess.EnsureMember(changed, actor);
        var recipients = ConversationAccess.ActiveIds(changed);
        var receipt = new ReceiptDto(
            changed.Id,
            actor.Id,
            participant.LastDeliveredSequence,
            participant.LastReadSequence);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.ReceiptUpdated,
            receipt,
            ct);
    }
}
