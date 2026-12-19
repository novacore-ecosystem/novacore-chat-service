namespace NovaCore.Chat.Application.Features.Conversations.Commands.ChangeNotification;

public sealed class ChangeNotificationHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor) : ICommandHandler<ChangeNotificationCommand>
{
    public async Task Handle(
        ChangeNotificationCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);

        await conversationWriteService.ChangeNotificationAsync(
            request.Id,
            actor.Id,
            request.Mode,
            request.MutedUntil,
            ct);
    }
}
