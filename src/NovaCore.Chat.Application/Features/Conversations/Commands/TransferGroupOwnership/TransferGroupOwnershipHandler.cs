namespace NovaCore.Chat.Application.Features.Conversations.Commands.TransferGroupOwnership;

public sealed class TransferGroupOwnershipHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices) : ICommandHandler<TransferGroupOwnershipCommand>
{
    public async Task Handle(
        TransferGroupOwnershipCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAllowed(
            conversation,
            actor,
            GroupAction.TransferOwnership);

        var changed = await conversationWriteService.TransferOwnershipAsync(
            request.Id,
            actor.Id,
            request.UserId,
            ct);
        await notices.PostAsync(
            request.Id,
            actor.Id,
            $"owner.changed:{request.UserId}",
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
