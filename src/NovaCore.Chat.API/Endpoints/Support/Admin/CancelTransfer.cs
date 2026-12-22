using NovaCore.Chat.Application.Features.Support.Commands.CancelTransfer;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class CancelTransferEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Cancel Transfer API",
        "",
        "## User story",
        "As a support agent, I cancel a transfer I requested.",
        "",
        "## Notes",
        "- Requires permission `chat-service:supports:serve`.",
        "- Route values: `id`, `transferId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/support/conversations/{id:guid}/transfers/{transferId:guid}/cancel", async (
            [FromRoute] Guid id,
            [FromRoute] Guid transferId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CancelTransferCommand(id, transferId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_CancelTransfer")
        .WithDisplayName("Cancel Transfer API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
