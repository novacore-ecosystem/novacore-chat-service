using NovaCore.Chat.Application.Features.Messages.Commands.HideMessage;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class HideMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Hide Message API",
        "",
        "## User story",
        "As a user with the right permission, I can hide message.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/messages/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new HideMessageCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_HideMessage")
        .WithDisplayName("Hide Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
