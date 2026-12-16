using NovaCore.Chat.Application.Features.Conversations.Commands.MarkRead;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record MarkReadRequest(long Sequence);

public sealed class MarkReadEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/conversations/{id:guid}/read",
                async (
                    [FromRoute] Guid id,
                    [FromBody] MarkReadRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new MarkReadCommand(id, request.Sequence);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_MarkRead")
            .WithDisplayName("Mark Read API")
            .Produces<ApiResponse<bool>>();
    }
}
