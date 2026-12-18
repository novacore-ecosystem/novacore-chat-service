using NovaCore.Chat.Application.Features.Conversations.Commands.TransferGroupOwnership;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record TransferGroupOwnershipRequest(Guid UserId);

public sealed class TransferGroupOwnershipEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Transfer Group Ownership API",
        "",
        "## User story",
        "As a user with the right permission, I can transfer group ownership.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/conversations/{id:guid}/owner", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
