using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Commands.UpdateNote;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed record UpdateNoteRequest(
    string Content,
    bool IsPinned);

public sealed class UpdateNoteEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/support/conversations/{id:guid}/notes/{noteId:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
