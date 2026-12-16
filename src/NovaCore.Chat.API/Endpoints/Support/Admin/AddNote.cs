using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Commands.AddNote;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record AddNoteRequest(
    string Content,
    bool IsPinned);

public sealed class AddNoteEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/support/conversations/{id:guid}/notes",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}
