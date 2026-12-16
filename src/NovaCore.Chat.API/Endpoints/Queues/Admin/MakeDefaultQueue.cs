using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Setup.Commands.MakeDefaultQueue;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed class MakeDefaultQueueEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/queues/{id:guid}/default",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new MakeDefaultQueueCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Queues (Admin)")
            .RequirePermissions(ChatPermissions.Setup.Manage)
            .WithSummary("Chat_MakeDefaultQueue")
            .WithDisplayName("Make Default Queue API")
            .Produces<ApiResponse<bool>>();
    }
}
