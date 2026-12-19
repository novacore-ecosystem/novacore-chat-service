namespace NovaCore.Chat.Application.Features.Conversations.Commands.LeaveGroup;

public sealed class LeaveGroupHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices) : ICommandHandler<LeaveGroupCommand>
{
    public async Task Handle(
        LeaveGroupCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);

        var changed = await conversationWriteService.LeaveAsync(
            request.Id,
            actor.Id,
            ct);
        if (changed.Status != ConversationStatus.Closed)
            await notices.PostAsync(
                request.Id,
                actor.Id,
                $"member.left:{actor.Id}",
                ct);

        var recipients = ConversationAccess.ActiveIds(changed);
        var payload = new ConversationRefDto(changed.Id);
        await notifier.NotifyAsync(
            [.. recipients, actor.Id],
            ChatEvents.ConversationChanged,
            payload,
            ct);
    }
}
