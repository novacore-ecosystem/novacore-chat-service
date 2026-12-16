using NovaCore.Chat.Application.Features.Support.Commands.RefreshGuestSession;

namespace NovaCore.Chat.API.Endpoints.GuestSessions;

public sealed class RefreshGuestSessionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/guest-sessions/refresh",
                async (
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
            .Produces<ApiResponse<GuestSessionDto>>();
    }
}
