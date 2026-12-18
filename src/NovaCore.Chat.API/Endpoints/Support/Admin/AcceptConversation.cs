using NovaCore.Chat.Application.Features.Support.Commands.AcceptConversation;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class AcceptConversationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Accept Conversation API",
        "",
        "## User story",
        "As a user with the right permission, I can accept conversation.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/support/conversations/{id:guid}/accept", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AcceptConversationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_AcceptConversation")
        .WithDisplayName("Accept Conversation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
