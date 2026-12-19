using NovaCore.Chat.Application.Features.Conversations.Commands.CreateGroupConversation;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record CreateGroupConversationRequest(
    string Title,
    Guid[] MemberIds);

public sealed class CreateGroupConversationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Group Conversation API",
        "",
        "## User story",
        "As a user, I create a group conversation with a title and members.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- I become the owner of the group.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/conversations/groups", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
