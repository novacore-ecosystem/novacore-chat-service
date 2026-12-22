using NovaCore.Chat.Application.Features.Support.Commands.AcceptTransfer;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class AcceptTransferEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Accept Transfer API",
        "",
        "## User story",
        "As a support agent, I accept a conversation another agent transferred to me.",
        "",
        "## Notes",
        "- Requires permission `chat-service:supports:serve`.",
        "- Route values: `id`, `transferId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/support/conversations/{id:guid}/transfers/{transferId:guid}/accept", async (
            [FromRoute] Guid id,
            [FromRoute] Guid transferId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AcceptTransferCommand(id, transferId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_AcceptTransfer")
        .WithDisplayName("Accept Transfer API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
