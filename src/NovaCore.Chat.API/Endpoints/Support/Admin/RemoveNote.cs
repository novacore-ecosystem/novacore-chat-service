using NovaCore.Chat.Application.Features.Support.Commands.RemoveNote;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class RemoveNoteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Note API",
        "",
        "## User story",
        "As a user with the right permission, I can remove note.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
        "- Route values: `id`, `noteId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/support/conversations/{id:guid}/notes/{noteId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid noteId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveNoteCommand(id, noteId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_RemoveNote")
        .WithDisplayName("Remove Note API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
