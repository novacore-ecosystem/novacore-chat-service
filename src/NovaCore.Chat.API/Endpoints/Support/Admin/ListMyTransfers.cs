using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Queries.ListMyTransfers;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class ListMyTransfersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/support/transfers/mine",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListMyTransfersQuery();
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<TransferDto>>.Ok(result);
                })
            .WithTags("Support (Admin)")
            .RequirePermissions(ChatPermissions.Support.Serve)
            .WithSummary("Chat_ListMyTransfers")
            .WithDisplayName("List My Transfers API")
            .Produces<ApiResponse<IReadOnlyList<TransferDto>>>();
    }
}
