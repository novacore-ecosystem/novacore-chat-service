namespace NovaCore.Chat.Application.Features.Conversations.Queries.GetConversation;

public sealed class GetConversationHandler(
    IConversationReadService conversationReadService,
    IChatActor actor) : IQueryHandler<GetConversationQuery, ConversationDto>
{
    public async Task<ConversationDto> Handle(
        GetConversationQuery request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureCanRead(conversation, actor);

        return ConversationDto.From(conversation);
    }
}
