namespace NovaCore.Chat.Application.Features.Conversations.Commands.SetGroupDeputy;

public sealed class SetGroupDeputyHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices) : ICommandHandler<SetGroupDeputyCommand>
{
    public async Task Handle(
        SetGroupDeputyCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAllowed(
            conversation,
            actor,
            GroupAction.ManageDeputies);

        var changed = await conversationWriteService.SetDeputyAsync(
            request.Id,
            request.UserId,
            request.IsDeputy,
            ct);
        var notice = request.IsDeputy
            ? "deputy.appointed"
            : "deputy.dismissed";
        await notices.PostAsync(
            request.Id,
            actor.Id,
            $"{notice}:{request.UserId}",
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
