namespace NovaCore.Chat.Application.Features.Conversations.Commands.AddGroupMembers;

public sealed class AddGroupMembersHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices) : ICommandHandler<AddGroupMembersCommand>
{
    public async Task Handle(
        AddGroupMembersCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAllowed(
            conversation,
            actor,
            GroupAction.AddMember);

        var changed = await conversationWriteService.AddMembersAsync(
            request.Id,
            request.UserIds,
            ct);
        await notices.PostAsync(
            request.Id,
            actor.Id,
            $"member.added:{string.Join(',', request.UserIds)}",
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
