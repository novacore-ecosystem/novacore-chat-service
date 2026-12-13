namespace NovaCore.Chat.Application.Features.Support.Queries.SearchSupportConversations;

public sealed record SearchSupportConversationsQuery(
    ConversationStatus? Status,
    Guid? QueueId,
    Guid? AssigneeId,
    Guid? ContactId,
    Guid? TagId,
    int Page,
    int PageSize) : IQuery<PaginatedResult<ConversationSummaryDto>>;
