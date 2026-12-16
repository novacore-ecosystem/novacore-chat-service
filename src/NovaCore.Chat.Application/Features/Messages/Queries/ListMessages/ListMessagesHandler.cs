namespace NovaCore.Chat.Application.Features.Messages.Queries.ListMessages;

public sealed class ListMessagesHandler(
    IConversationReadService conversationReadService,
    IMessageReadService messageReadService,
    IChatActor actor) : IQueryHandler<ListMessagesQuery, IReadOnlyList<MessageDto>>
{
    public async Task<IReadOnlyList<MessageDto>> Handle(
        ListMessagesQuery request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.ConversationId,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.ConversationId);
        ConversationAccess.EnsureCanRead(conversation, actor);

        var messages = await messageReadService.ListAsync(
            request.ConversationId,
            actor.Id,
            request.BeforeSequence,
            request.AfterSequence,
            request.Limit,
            ct);
        var items = messages
            .Select(MessageDto.From)
            .ToList();

        return items;
    }
}
