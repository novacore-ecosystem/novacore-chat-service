using NovaCore.Chat.Application.Features.Support.Commands.RefreshGuestSession;

namespace NovaCore.Chat.API.Endpoints.GuestSessions;

public sealed class RefreshGuestSessionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Refresh Guest Session API",
        "",
        "## User story",
        "As a guest, I renew my guest session before it expires.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Only guest sessions can be renewed (403 otherwise).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/guest-sessions/refresh", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RefreshGuestSessionCommand();
            var session = await sender.Send(command, ct);
            return ApiResponse<GuestSessionDto>.Ok(session);
        })
        .WithTags("GuestSessions")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_RefreshGuestSession")
        .WithDisplayName("Refresh Guest Session API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<GuestSessionDto>>();
    }
}
