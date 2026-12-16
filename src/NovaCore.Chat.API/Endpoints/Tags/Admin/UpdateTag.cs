using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Setup.Commands.UpdateTag;

namespace NovaCore.Chat.API.Endpoints.Tags.Admin;

public sealed record UpdateTagRequest(
    string Name,
    string? Color,
    int SortOrder,
    bool IsActive);

public sealed class UpdateTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/tags/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromBody] UpdateTagRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new UpdateTagCommand(
                        id,
                        request.Name,
                        request.Color,
                        request.SortOrder,
                        request.IsActive);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Tags (Admin)")
            .RequirePermissions(ChatPermissions.Setup.Manage)
            .WithSummary("Chat_UpdateTag")
            .WithDisplayName("Update Tag API")
            .Produces<ApiResponse<bool>>();
    }
}
