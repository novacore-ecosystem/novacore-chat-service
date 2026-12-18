using NovaCore.Chat.Application.Features.Conversations.Commands.AddGroupMembers;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record AddGroupMembersRequest(Guid[] UserIds);

public sealed class AddGroupMembersEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Add Group Members API",
        "",
        "## User story",
        "As a group member with the right to invite, I add people to a group conversation.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- `userIds` is required. A group holds at most 1000 people.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/conversations/{id:guid}/members", async (
            [FromRoute] Guid id,
            [FromBody] AddGroupMembersRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddGroupMembersCommand(
                id,
                request.UserIds);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_AddGroupMembers")
        .WithDisplayName("Add Group Members API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
