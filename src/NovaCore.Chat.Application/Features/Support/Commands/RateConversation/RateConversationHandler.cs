namespace NovaCore.Chat.Application.Features.Support.Commands.RateConversation;

public sealed class RateConversationHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor) : ICommandHandler<RateConversationCommand>
{
    public async Task Handle(
        RateConversationCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureMember(conversation, actor);
        if (conversation.AssigneeId == actor.Id)
            throw new ForbiddenException("Only the customer can rate the conversation.");

        await conversationWriteService.RateAsync(
            request.Id,
            request.Stars,
            request.Comment,
            ct);
    }
}
