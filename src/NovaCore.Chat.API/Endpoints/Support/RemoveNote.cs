using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Commands.RemoveNote;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed class RemoveNoteEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/support/conversations/{id:guid}/notes/{noteId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid noteId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveNoteCommand(id, noteId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Support")
        .RequirePermissions(ChatPermissions.Support.Serve)
        .WithSummary("Chat_RemoveNote")
        .WithDisplayName("Remove Note API")
        .Produces<ApiResponse<bool>>();
    }
}
