using NovaCore.Chat.Application.Features.Support.Commands.AddNote;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record AddNoteRequest(
    string Content,
    bool IsPinned,
    string? AuthorName = null);

public sealed class AddNoteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Add Note API",
        "",
        "## User story",
        "As a support agent, I add an internal note to a conversation.",
        "",
        "## Notes",
        "- `authorName` is optional: staff leave it out (the token name is used); a bot sends its own label.",
        "- Requires permission `chat-service:supports:serve`.",
        "- Route values: `id`.",
        "- Notes are visible to agents only. `isPinned` keeps the note on top.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/support/conversations/{id:guid}/notes", async (
            [FromRoute] Guid id,
            [FromBody] AddNoteRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddNoteCommand(
                id,
                request.Content,
                request.IsPinned,
                request.AuthorName);
            var noteId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(noteId);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_AddNote")
        .WithDisplayName("Add Note API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
