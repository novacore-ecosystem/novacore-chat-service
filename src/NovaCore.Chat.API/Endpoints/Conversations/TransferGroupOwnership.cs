using NovaCore.Chat.Application.Features.Conversations.Commands.TransferGroupOwnership;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record TransferGroupOwnershipRequest(Guid UserId);

public sealed class TransferGroupOwnershipEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/conversations/{id:guid}/owner",
                async (
                    [FromRoute] Guid id,
                    [FromBody] TransferGroupOwnershipRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new TransferGroupOwnershipCommand(
                        id,
                        request.UserId);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Conversations")
            .RequireAuthorization()
            .WithSummary("Chat_TransferGroupOwnership")
            .WithDisplayName("Transfer Group Ownership API")
            .Produces<ApiResponse<bool>>();
    }
}
