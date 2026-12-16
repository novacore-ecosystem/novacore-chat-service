using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Setup.Commands.UpdateQueue;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed record UpdateQueueRequest(
    string Name,
    string? Description,
    int SortOrder,
    bool IsActive);

public sealed class UpdateQueueEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/queues/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateQueueRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateQueueCommand(
                        id,
                        request.Name,
                        request.Description,
                        request.SortOrder,
                        request.IsActive);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Queues (Admin)")
            .RequirePermissions(ChatPermissions.Setup.Manage)
            .WithSummary("Chat_UpdateQueue")
            .WithDisplayName("Update Queue API")
            .Produces<ApiResponse<bool>>();
    }
}
