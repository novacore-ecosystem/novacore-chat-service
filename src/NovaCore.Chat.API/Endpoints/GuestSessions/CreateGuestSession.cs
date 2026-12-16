using NovaCore.Chat.API.Security;
using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Support.Commands.CreateGuestSession;

namespace NovaCore.Chat.API.Endpoints.GuestSessions;

public sealed record CreateGuestSessionRequest(
    string DisplayName,
    string? Email,
    string? Phone);

public sealed class CreateGuestSessionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/guest-sessions",
                async (
                    [FromBody] CreateGuestSessionRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateGuestSessionCommand(
                        request.DisplayName,
                        request.Email,
                        request.Phone);
                    var session = await sender.Send(command, ct);
                    return ApiResponse<GuestSessionDto>.Ok(session);
                })
            .WithTags("GuestSessions")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimits.GuestSession)
            .WithSummary("Chat_CreateGuestSession")
            .WithDisplayName("Create Guest Session API")
            .Produces<ApiResponse<GuestSessionDto>>();
    }
}
