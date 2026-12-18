using NovaCore.Chat.Application.Features.Conversations.Queries.GetConversation;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class GetConversationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Conversation API",
        "",
        "## User story",
        "As a user with the right permission, I can get conversation.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/conversations/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConversationDto>>();
    }
}
