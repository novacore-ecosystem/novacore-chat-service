using NovaCore.Chat.Application.Features.Setup.Commands.UpdateQueue;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed record UpdateQueueRequest(
    string Name,
    string? Description,
    int SortOrder,
    bool IsActive);

public sealed class UpdateQueueEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Queue API",
        "",
        "## User story",
        "As a support administrator, I rename, reorder or deactivate a queue.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/queues/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
