using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Setup.Queries.ListQueues;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed class ListQueuesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/queues",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListQueuesQuery();
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<QueueDto>>.Ok(result);
                })
            .WithTags("Queues (Admin)")
            .RequirePermissions(
                ChatPermissions.Setup.View,
                ChatPermissions.Support.Serve)
            .WithSummary("Chat_ListQueues")
            .WithDisplayName("List Queues API")
            .Produces<ApiResponse<IReadOnlyList<QueueDto>>>();
    }
}
