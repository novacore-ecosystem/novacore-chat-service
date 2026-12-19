namespace NovaCore.Chat.Application.Features.Conversations.Commands.RemoveGroupMember;

public sealed class RemoveGroupMemberHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices) : ICommandHandler<RemoveGroupMemberCommand>
{
    public async Task Handle(
        RemoveGroupMemberCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAllowed(
            conversation,
            actor,
            GroupAction.RemoveMember);
        var target = conversation.FindActive(request.UserId)
            ?? throw new NotFoundException(nameof(ConversationParticipant), request.UserId);
        if (target.Role != ParticipantRole.Member)
            ConversationAccess.EnsureAllowed(
                conversation,
                actor,
                GroupAction.ManageDeputies);

        var changed = await conversationWriteService.RemoveMemberAsync(
            request.Id,
            request.UserId,
            ct);
        await notices.PostAsync(
            request.Id,
            actor.Id,
            $"member.removed:{request.UserId}",
            ct);

        var recipients = ConversationAccess.ActiveIds(changed);
        var payload = new ConversationRefDto(changed.Id);
        await notifier.NotifyAsync(
            [.. recipients, request.UserId],
            ChatEvents.ConversationChanged,
            payload,
            ct);
    }
}
