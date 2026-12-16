using NovaCore.Chat.Application.Features.Conversations.Commands.CreateDirectConversation;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record CreateDirectConversationRequest(Guid OtherUserId);

public sealed class CreateDirectConversationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/conversations/direct",
                async (
                    [FromBody] CreateDirectConversationRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateDirectConversationCommand(request.OtherUserId);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_CreateDirectConversation")
            .WithDisplayName("Create Direct Conversation API")
            .Produces<ApiResponse<Guid>>();
    }
}
