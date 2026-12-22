using NovaCore.Chat.Application.Features.Support.Queries.SearchSupportConversations;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class SearchSupportConversationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Support Conversations API",
        "",
        "## User story",
        "As a support agent or supervisor, I search support conversations.",
        "",
        "## Notes",
        "- Requires permission `chat-service:supports:view` or `chat-service:supports:serve`.",
        "- Filter by `text`, `status`, `queueId`, `assigneeId`, `contactId` and `tagId`. `page` starts at 1.",
        "",
        "## Values",
        "- `status`: `Queued` | `Open` | `Closed`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/support/conversations", async (
            [FromQuery] ConversationStatus? status,
            [FromQuery] Guid? queueId,
            [FromQuery] Guid? assigneeId,
            [FromQuery] Guid? contactId,
            [FromQuery] Guid? tagId,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchSupportConversationsQuery(
                status,
                queueId,
                assigneeId,
                contactId,
                tagId,
                page ?? 1,
                pageSize ?? 20);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<ConversationSummaryDto>>.Ok(result);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(
                ChatPermissions.Support.View,
                ChatPermissions.Support.Serve)
        .WithSummary("Chat_SearchSupportConversations")
        .WithDisplayName("Search Support Conversations API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<ConversationSummaryDto>>>();
    }
}
