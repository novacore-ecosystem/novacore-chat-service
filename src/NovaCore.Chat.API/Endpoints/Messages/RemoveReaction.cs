using NovaCore.Chat.Application.Features.Messages.Commands.RemoveReaction;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class RemoveReactionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/messages/{id:guid}/reaction",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RemoveReactionCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Messages")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_RemoveReaction")
            .WithDisplayName("Remove Reaction API")
            .Produces<ApiResponse<bool>>();
    }
}
