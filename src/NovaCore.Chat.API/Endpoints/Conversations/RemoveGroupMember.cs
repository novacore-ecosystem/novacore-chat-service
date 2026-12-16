using NovaCore.Chat.Application.Features.Conversations.Commands.RemoveGroupMember;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed class RemoveGroupMemberEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/conversations/{id:guid}/members/{userId:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromRoute] Guid userId,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RemoveGroupMemberCommand(id, userId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_RemoveGroupMember")
            .WithDisplayName("Remove Group Member API")
            .Produces<ApiResponse<bool>>();
    }
}
