using NovaCore.Chat.Application.Features.Support.Commands.UpdateNote;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record UpdateNoteRequest(
    string Content,
    bool IsPinned);

public sealed class UpdateNoteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Note API",
        "",
        "## User story",
        "As a user with the right permission, I can update note.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
        "- Route values: `id`, `noteId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/support/conversations/{id:guid}/notes/{noteId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid noteId,
            [FromBody] UpdateNoteRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateNoteCommand(
                id,
                noteId,
                request.Content,
                request.IsPinned);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_UpdateNote")
        .WithDisplayName("Update Note API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
