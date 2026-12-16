using NovaCore.Chat.Application.Features.Messages.Commands.ReactToMessage;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed record ReactToMessageRequest(ReactionType Type);

public sealed class ReactToMessageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/messages/{id:guid}/reaction",
                async (
                    [FromRoute] Guid id,
                    [FromBody] ReactToMessageRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ReactToMessageCommand(id, request.Type);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Messages")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_ReactToMessage")
            .WithDisplayName("React To Message API")
            .Produces<ApiResponse<bool>>();
    }
}
