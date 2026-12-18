using NovaCore.Chat.Application.Features.Conversations.Commands.PinMessage;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class PinMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Pin Message API",
        "",
        "## User story",
        "As a user with the right permission, I can pin message.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`, `messageId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/conversations/{id:guid}/pins/{messageId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid messageId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PinMessageCommand(id, messageId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_PinMessage")
        .WithDisplayName("Pin Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
