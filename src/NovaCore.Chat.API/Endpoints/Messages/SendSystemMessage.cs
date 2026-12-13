using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Messages.Commands.SendSystemMessage;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed record SendSystemMessageRequest(string Content);

public sealed class SendSystemMessageEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/conversations/{id:guid}/system-messages", async (
            [FromRoute] Guid id,
            [FromBody] SendSystemMessageRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SendSystemMessageCommand(id, request.Content);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Messages")
        .RequirePermissions(ChatPermissions.SystemMessage.Send)
        .WithSummary("Chat_SendSystemMessage")
        .WithDisplayName("Send System Message API")
        .Produces<ApiResponse<bool>>();
    }
}
