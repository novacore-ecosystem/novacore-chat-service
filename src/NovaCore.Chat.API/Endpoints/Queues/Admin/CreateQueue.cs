using NovaCore.Chat.Application.Features.Setup.Commands.CreateQueue;

namespace NovaCore.Chat.API.Endpoints.Queues.Admin;

public sealed record CreateQueueRequest(
    string Code,
    string Name,
    string? Description,
    int SortOrder);

public sealed class CreateQueueEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Queue API",
        "",
        "## User story",
        "As a user with the right permission, I can create queue.",
        "",
        "## Notes",
        "- Requires permission `chat-setup:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/queues", async (
            [FromBody] CreateQueueRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateQueueCommand(
                request.Code,
                request.Name,
                request.Description,
                request.SortOrder);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Queues (Admin)")
        .RequirePermissions(ChatPermissions.Setup.Manage)
        .WithSummary("Chat_CreateQueue")
        .WithDisplayName("Create Queue API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
