using NovaCore.Chat.Application.Features.Messages.Commands.HideMessage;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class HideMessageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/messages/{id:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
