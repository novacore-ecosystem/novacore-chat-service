using NovaCore.Chat.Application.Features.Conversations.Commands.UnpinMessage;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class UnpinMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Unpin Message API",
        "",
        "## User story",
        "As a user with the right permission, I can unpin message.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`, `messageId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/conversations/{id:guid}/pins/{messageId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid messageId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UnpinMessageCommand(id, messageId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_UnpinMessage")
        .WithDisplayName("Unpin Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
