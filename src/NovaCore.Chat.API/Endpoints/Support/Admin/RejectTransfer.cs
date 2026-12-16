using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Commands.RejectTransfer;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class RejectTransferEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/support/conversations/{id:guid}/transfers/{transferId:guid}/reject",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
