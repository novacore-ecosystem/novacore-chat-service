using NovaCore.Chat.Application.Features.Support.Queries.ListMyTransfers;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class ListMyTransfersEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List My Transfers API",
        "",
        "## User story",
        "As a support agent, I list transfers waiting for me to accept or reject.",
        "",
        "## Notes",
        "- Requires permission `chat-service:supports:serve`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/support/transfers/mine", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<TransferDto>>>();
    }
}
