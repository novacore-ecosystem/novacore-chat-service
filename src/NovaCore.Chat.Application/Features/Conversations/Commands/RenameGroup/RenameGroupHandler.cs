namespace NovaCore.Chat.Application.Features.Conversations.Commands.RenameGroup;

public sealed class RenameGroupHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<RenameGroupCommand>
{
    public async Task Handle(
        RenameGroupCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAllowed(
            conversation,
            actor,
            GroupAction.EditDetails);

        var changed = await conversationWriteService.RenameAsync(
            request.Id,
            request.Title,
            request.Description,
            request.AvatarUrl,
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
