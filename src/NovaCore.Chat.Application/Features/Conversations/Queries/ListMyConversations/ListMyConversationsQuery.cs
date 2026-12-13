namespace NovaCore.Chat.Application.Features.Conversations.Queries.ListMyConversations;

public sealed record ListMyConversationsQuery(
    int Page,
    int PageSize) : IQuery<PaginatedResult<ConversationSummaryDto>>;
