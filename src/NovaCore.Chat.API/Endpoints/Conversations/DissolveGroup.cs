using NovaCore.Chat.Application.Features.Conversations.Commands.DissolveGroup;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class DissolveGroupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Dissolve Group API",
        "",
        "## User story",
        "As a user with the right permission, I can dissolve group.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/conversations/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DissolveGroupCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization()
        .WithSummary("Chat_DissolveGroup")
        .WithDisplayName("Dissolve Group API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
