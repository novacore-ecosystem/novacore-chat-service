using NovaCore.Chat.Application.Features.Conversations.Commands.UnpinMessage;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class UnpinMessageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/conversations/{id:guid}/pins/{messageId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid messageId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UnpinMessageCommand(id, messageId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_UnpinMessage")
            .WithDisplayName("Unpin Message API")
            .Produces<ApiResponse<bool>>();
    }
}
