using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Commands.RequestTransfer;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record RequestTransferRequest(
    Guid ToUserId,
    string? Reason);

public sealed class RequestTransferEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/support/conversations/{id:guid}/transfers",
                async (
                    [FromRoute] Guid id,
                    [FromBody] RequestTransferRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RequestTransferCommand(
                        id,
                        request.ToUserId,
                        request.Reason);
                    var transfer = await sender.Send(command, ct);
                    return ApiResponse<TransferDto>.Ok(transfer);
                })
            .WithTags("Support (Admin)")
            .RequirePermissions(ChatPermissions.Support.Serve)
            .WithSummary("Chat_RequestTransfer")
            .WithDisplayName("Request Transfer API")
            .Produces<ApiResponse<TransferDto>>();
    }
}
