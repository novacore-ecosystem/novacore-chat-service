using NovaCore.Chat.Application.Features.Conversations.Commands.MarkDelivered;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record MarkDeliveredRequest(long Sequence);

public sealed class MarkDeliveredEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Mark Delivered API",
        "",
        "## User story",
        "As a user with the right permission, I can mark delivered.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/conversations/{id:guid}/delivered", async (
            [FromRoute] Guid id,
            [FromBody] MarkDeliveredRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MarkDeliveredCommand(
                id,
                request.Sequence);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_MarkDelivered")
        .WithDisplayName("Mark Delivered API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
