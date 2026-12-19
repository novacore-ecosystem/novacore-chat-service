using NovaCore.Chat.Application.Features.Conversations.Commands.MarkRead;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record MarkReadRequest(long Sequence);

public sealed class MarkReadEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Mark Read API",
        "",
        "## User story",
        "As a member, I mark messages as read up to a sequence.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- `sequence` is the highest message sequence read.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/conversations/{id:guid}/read", async (
            [FromRoute] Guid id,
            [FromBody] MarkReadRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new MarkReadCommand(id, request.Sequence);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_MarkRead")
        .WithDisplayName("Mark Read API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
