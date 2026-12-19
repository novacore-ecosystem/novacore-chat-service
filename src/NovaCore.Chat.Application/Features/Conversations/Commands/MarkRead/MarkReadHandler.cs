namespace NovaCore.Chat.Application.Features.Conversations.Commands.MarkRead;

public sealed class MarkReadHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<MarkReadCommand>
{
    public async Task Handle(
        MarkReadCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);

        var changed = await conversationWriteService.MarkReadAsync(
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
