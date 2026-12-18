using NovaCore.Chat.Application.Features.Conversations.Commands.SetGroupDeputy;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class DismissGroupDeputyEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Dismiss Group Deputy API",
        "",
        "## User story",
        "As a user with the right permission, I can dismiss group deputy.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`, `userId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/conversations/{id:guid}/deputies/{userId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid userId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetGroupDeputyCommand(
                id,
                userId,
                IsDeputy: false);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_DismissGroupDeputy")
        .WithDisplayName("Dismiss Group Deputy API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
