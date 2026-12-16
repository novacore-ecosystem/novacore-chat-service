using NovaCore.Chat.Application.Features.Conversations.Commands.RenameGroup;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record RenameGroupRequest(
    string Title,
    string? Description,
    string? AvatarUrl);

public sealed class RenameGroupEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/conversations/{id:guid}/group",
                async (
                    [FromRoute] Guid id,
                    [FromBody] RenameGroupRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RenameGroupCommand(
                        id,
                        request.Title,
                        request.Description,
                        request.AvatarUrl);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_RenameGroup")
            .WithDisplayName("Rename Group API")
            .Produces<ApiResponse<bool>>();
    }
}
