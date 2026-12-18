using NovaCore.Chat.Application.Features.Messages.Commands.RecallMessage;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class RecallMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Recall Message API",
        "",
        "## User story",
        "As the sender, I recall a message I sent.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- Only the sender can recall, and only within the recall window. The message stays in the history as recalled.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/messages/{id:guid}/recall", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RecallMessageCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_RecallMessage")
        .WithDisplayName("Recall Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
