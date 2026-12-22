using NovaCore.Chat.Application.Features.Setup.Queries.ListQueues;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed class ListQueuesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Queues API",
        "",
        "## User story",
        "As a support administrator or agent, I list the support queues.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:view` or `chat-service:supports:serve`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/queues", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<QueueDto>>>();
    }
}
