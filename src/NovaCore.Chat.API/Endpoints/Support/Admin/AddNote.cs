using NovaCore.Chat.Application.Features.Support.Commands.AddNote;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record AddNoteRequest(
    string Content,
    bool IsPinned);

public sealed class AddNoteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Add Note API",
        "",
        "## User story",
        "As a user with the right permission, I can add note.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
        "- Route values: `id`.",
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
                request.IsPinned);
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
