using NovaCore.Chat.Application.Features.Conversations.Commands.CreateGroupConversation;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record CreateGroupConversationRequest(
    string Title,
    Guid[] MemberIds);

public sealed class CreateGroupConversationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/conversations/groups",
                async (
                    [FromBody] CreateGroupConversationRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateGroupConversationCommand(
                        request.Title,
                        request.MemberIds);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_CreateGroupConversation")
            .WithDisplayName("Create Group Conversation API")
            .Produces<ApiResponse<Guid>>();
    }
}
