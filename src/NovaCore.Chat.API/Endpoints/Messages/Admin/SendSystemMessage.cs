using NovaCore.Chat.Application.Features.Messages.Commands.SendSystemMessage;

namespace NovaCore.Chat.API.Endpoints.Messages.Admin;

public sealed record SendSystemMessageRequest(string Content);

public sealed class SendSystemMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Send System Message API",
        "",
        "## User story",
        "As a backend service or administrator, I post a system message into a conversation.",
        "",
        "## Notes",
        "- Requires permission `chat-service:system-messages:send`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/conversations/{id:guid}/system-messages", async (
            [FromRoute] Guid id,
            [FromBody] SendSystemMessageRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SendSystemMessageCommand(
                id,
                request.Content);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Messages (Admin)")
        .RequirePermissions(ChatPermissions.SystemMessage.Send)
        .WithSummary("Chat_SendSystemMessage")
        .WithDisplayName("Send System Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
