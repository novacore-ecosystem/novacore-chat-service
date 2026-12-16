using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Conversations.Queries.GetConversation;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class GetConversationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/conversations/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetConversationQuery(id);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<ConversationDto>.Ok(result);
                })
            .WithTags("Conversations")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_GetConversation")
            .WithDisplayName("Get Conversation API")
            .Produces<ApiResponse<ConversationDto>>();
    }
}
