using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Commands.CancelTransfer;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed class CancelTransferEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/support/conversations/{id:guid}/transfers/{transferId:guid}/cancel", async (
            [FromRoute] Guid id,
            [FromRoute] Guid transferId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CancelTransferCommand(id, transferId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_CancelTransfer")
        .WithDisplayName("Cancel Transfer API")
        .Produces<ApiResponse<bool>>();
    }
}
