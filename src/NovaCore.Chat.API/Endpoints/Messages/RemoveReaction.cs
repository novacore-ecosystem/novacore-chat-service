using NovaCore.Chat.Application.Features.Messages.Commands.RemoveReaction;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class RemoveReactionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Reaction API",
        "",
        "## User story",
        "As a user with the right permission, I can remove reaction.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/messages/{id:guid}/reaction", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveReactionCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_RemoveReaction")
        .WithDisplayName("Remove Reaction API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
