using NovaCore.Chat.Application.Features.Conversations.Commands.SetGroupDeputy;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class AppointGroupDeputyEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/conversations/{id:guid}/deputies/{userId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid userId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetGroupDeputyCommand(
                        id,
                        userId,
                        IsDeputy: true);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_AppointGroupDeputy")
            .WithDisplayName("Appoint Group Deputy API")
            .Produces<ApiResponse<bool>>();
    }
}
