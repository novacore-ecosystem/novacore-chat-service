using NovaCore.Chat.Application.Features.Support.Commands.RejectTransfer;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class RejectTransferEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reject Transfer API",
        "",
        "## User story",
        "As a support agent, I reject a transfer sent to me.",
        "",
        "## Notes",
        "- Requires permission `chat-service:supports:serve`.",
        "- Route values: `id`, `transferId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/support/conversations/{id:guid}/transfers/{transferId:guid}/reject", async (
            [FromRoute] Guid id,
            [FromRoute] Guid transferId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RejectTransferCommand(id, transferId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_RejectTransfer")
        .WithDisplayName("Reject Transfer API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
