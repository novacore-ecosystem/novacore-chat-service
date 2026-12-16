using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Conversations.Queries.ListMyConversations;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class ListMyConversationsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/conversations",
                async (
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
            .Produces<ApiResponse<PaginatedResult<ConversationSummaryDto>>>();
    }
}
