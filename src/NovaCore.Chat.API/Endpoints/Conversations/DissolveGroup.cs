using NovaCore.Chat.Application.Features.Conversations.Commands.DissolveGroup;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class DissolveGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/conversations/{id:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
