using NovaCore.Chat.Application.Features.Conversations.Commands.LeaveGroup;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class LeaveGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Leave Group API",
        "",
        "## User story",
        "As a user with the right permission, I can leave group.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/conversations/{id:guid}/leave", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new LeaveGroupCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_LeaveGroup")
        .WithDisplayName("Leave Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
