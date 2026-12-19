using NovaCore.Chat.Application.Features.Conversations.Commands.RemoveGroupMember;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class RemoveGroupMemberEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Group Member API",
        "",
        "## User story",
        "As the group owner or a deputy, I remove a member from a group.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`, `userId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/conversations/{id:guid}/members/{userId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid userId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveGroupMemberCommand(id, userId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_RemoveGroupMember")
        .WithDisplayName("Remove Group Member API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
