namespace NovaCore.Chat.Application.Features.Conversations.Queries.ListMyConversations;

public sealed class ListMyConversationsHandler(
    IConversationReadService conversationReadService,
    IChatActor actor) : IQueryHandler<ListMyConversationsQuery, PaginatedResult<ConversationSummaryDto>>
{
    public async Task<PaginatedResult<ConversationSummaryDto>> Handle(
        ListMyConversationsQuery request,
        CancellationToken ct = default)
    {
        var page = await conversationReadService.ListForParticipantAsync(
            actor.Id,
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(ConversationSummaryDto.From)
            .ToList();

        return PaginatedResult<ConversationSummaryDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
