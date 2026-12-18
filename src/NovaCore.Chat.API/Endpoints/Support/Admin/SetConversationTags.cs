using NovaCore.Chat.Application.Features.Support.Commands.SetConversationTags;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record SetConversationTagsRequest(Guid[] TagIds);

public sealed class SetConversationTagsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Conversation Tags API",
        "",
        "## User story",
        "As a user with the right permission, I can set conversation tags.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/support/conversations/{id:guid}/tags", async (
            [FromRoute] Guid id,
            [FromBody] SetConversationTagsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetConversationTagsCommand(
                id,
                request.TagIds);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_SetConversationTags")
        .WithDisplayName("Set Conversation Tags API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
