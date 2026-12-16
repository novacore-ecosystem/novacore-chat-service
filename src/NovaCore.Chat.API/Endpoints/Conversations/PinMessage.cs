using NovaCore.Chat.Application.Features.Conversations.Commands.PinMessage;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class PinMessageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/conversations/{id:guid}/pins/{messageId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid messageId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new PinMessageCommand(id, messageId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_PinMessage")
            .WithDisplayName("Pin Message API")
            .Produces<ApiResponse<bool>>();
    }
}
