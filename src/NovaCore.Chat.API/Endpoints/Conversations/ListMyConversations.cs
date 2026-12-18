using NovaCore.Chat.Application.Features.Conversations.Queries.ListMyConversations;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class ListMyConversationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List My Conversations API",
        "",
        "## User story",
        "As a user, I list my conversations.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Filter with `status` and page with `page` and `pageSize`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/conversations", async (
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListMyConversationsQuery(
                page ?? 1,
                pageSize ?? 20);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<ConversationSummaryDto>>.Ok(result);
        })
        .WithTags("Conversations")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_ListMyConversations")
        .WithDisplayName("List My Conversations API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<ConversationSummaryDto>>>();
    }
}
