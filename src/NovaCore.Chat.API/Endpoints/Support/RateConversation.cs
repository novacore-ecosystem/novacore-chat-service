using NovaCore.Chat.Application.Features.Support.Commands.RateConversation;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed record RateConversationRequest(
    byte Stars,
    string? Comment);

public sealed class RateConversationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rate Conversation API",
        "",
        "## User story",
        "As a customer, I rate a finished support conversation.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- `stars` is 1 to 5. Only the customer can rate (403 otherwise).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/support/conversations/{id:guid}/rating", async (
            [FromRoute] Guid id,
            [FromBody] RateConversationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RateConversationCommand(
                id,
                request.Stars,
                request.Comment);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_RateConversation")
        .WithDisplayName("Rate Conversation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
