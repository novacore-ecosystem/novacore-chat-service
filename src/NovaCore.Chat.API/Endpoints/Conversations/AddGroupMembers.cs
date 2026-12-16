using NovaCore.Chat.Application.Features.Conversations.Commands.AddGroupMembers;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record AddGroupMembersRequest(Guid[] UserIds);

public sealed class AddGroupMembersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/conversations/{id:guid}/members",
                async (
                    [FromRoute] Guid id,
                    [FromBody] AddGroupMembersRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new AddGroupMembersCommand(
                        id,
                        request.UserIds);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_AddGroupMembers")
            .WithDisplayName("Add Group Members API")
            .Produces<ApiResponse<bool>>();
    }
}
