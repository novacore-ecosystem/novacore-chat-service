using NovaCore.Chat.Application.Features.Conversations.Commands.LeaveGroup;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class LeaveGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/conversations/{id:guid}/leave",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new LeaveGroupCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_LeaveGroup")
            .WithDisplayName("Leave Group API")
            .Produces<ApiResponse<bool>>();
    }
}
