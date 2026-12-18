using NovaCore.Chat.Application.Features.Support.Commands.CompleteConversation;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class CompleteConversationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Complete Conversation API",
        "",
        "## User story",
        "As a user with the right permission, I can complete conversation.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/support/conversations/{id:guid}/complete", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CompleteConversationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_CompleteConversation")
        .WithDisplayName("Complete Conversation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
