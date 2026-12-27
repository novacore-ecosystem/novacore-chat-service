using NovaCore.BuildingBlock.SharedKernel.Security;
using NovaCore.Chat.Application.Features.Channels.Commands.UpdateChannelAccount;

namespace NovaCore.Chat.API.Endpoints.Channels.Admin;

public sealed record UpdateChannelAccountRequest(
    string Name,
    string AppId,
    [Sensitive] string? SecretKey,
    [Sensitive(visibleTail: 4)] string? AccessToken,
    [Sensitive(visibleTail: 4)] string? RefreshToken,
    Guid? QueueId,
    bool IsActive);

public sealed class UpdateChannelAccountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Channel Account API",
        "",
        "## User story",
        "As an admin, I rotate the credentials of a connected account or switch it off.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:update`.",
        "- Route values: `id`. Secrets are write-only; leave `secretKey`, `accessToken` and `refreshToken` blank to keep the current ones. New tokens clear the `needsReauthorization` state.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/channels/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateChannelAccountRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateChannelAccountCommand(
                id,
                request.Name,
                request.AppId,
                request.SecretKey,
                request.AccessToken,
                request.RefreshToken,
                request.QueueId,
                request.IsActive);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(ChatPermissions.Setup.Update)
        .WithSummary("Chat_UpdateChannelAccount")
        .WithDisplayName("Update Channel Account API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
