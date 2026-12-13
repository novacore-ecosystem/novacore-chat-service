namespace NovaCore.Chat.Application.Features.Support.Queries.SearchSupportConversations;

public sealed class SearchSupportConversationsHandler(
    IConversationReadService conversationReadService) : IQueryHandler<SearchSupportConversationsQuery, PaginatedResult<ConversationSummaryDto>>
{
    public async Task<PaginatedResult<ConversationSummaryDto>> Handle(
        SearchSupportConversationsQuery request,
        CancellationToken ct = default)
    {
        var search = new SupportSearch(
            request.Status,
            request.QueueId,
            request.AssigneeId,
            request.ContactId,
            request.TagId);
        var page = await conversationReadService.SearchSupportAsync(
            search,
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
