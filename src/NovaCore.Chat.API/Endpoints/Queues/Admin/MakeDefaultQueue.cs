using NovaCore.Chat.Application.Features.Setup.Commands.MakeDefaultQueue;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed class MakeDefaultQueueEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Make Default Queue API",
        "",
        "## User story",
        "As a support administrator, I choose the queue that receives conversations when none is named.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/queues/{id:guid}/default", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
