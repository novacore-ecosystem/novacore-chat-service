using NovaCore.Chat.Application.Features.Conversations.Commands.RenameGroup;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record RenameGroupRequest(
    string Title,
    string? Description,
    string? AvatarUrl);

public sealed class RenameGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rename Group API",
        "",
        "## User story",
        "As the group owner or a deputy, I change a group's title, description or avatar.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/conversations/{id:guid}/group", async (
            [FromRoute] Guid id,
            [FromBody] RenameGroupRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RenameGroupCommand(
                id,
                request.Title,
                request.Description,
                request.AvatarUrl);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_RenameGroup")
        .WithDisplayName("Rename Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
