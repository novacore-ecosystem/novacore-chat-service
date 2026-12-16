namespace NovaCore.Chat.Application.Features.Conversations.Commands.DissolveGroup;

public sealed class DissolveGroupHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<DissolveGroupCommand>
{
    public async Task Handle(
        DissolveGroupCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAllowed(
            conversation,
            actor,
            GroupAction.Dissolve);

        var changed = await conversationWriteService.DissolveAsync(
            request.Id,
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
