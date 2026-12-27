using NovaCore.BuildingBlock.SharedKernel.Security;
using NovaCore.Chat.Application.Features.Channels.Commands.CreateChannelAccount;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.API.Endpoints.Channels.Admin;

public sealed record CreateChannelAccountRequest(
    ContactChannel Channel,
    string ExternalId,
    string Name,
    string AppId,
    [Sensitive] string SecretKey,
    [Sensitive(visibleTail: 4)] string AccessToken,
    [Sensitive(visibleTail: 4)] string? RefreshToken,
    Guid? QueueId);

public sealed class CreateChannelAccountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Channel Account API",
        "",
        "## User story",
        "As an admin, I connect a Zalo Official Account so customer messages reach the support queue.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:create`.",
        "- `externalId` is the Official Account id; `appId` and `secretKey` verify incoming events; `accessToken` sends replies and `refreshToken` renews it automatically (access token lasts about 25 hours on Zalo).",
        "- `queueId` is optional; empty uses the default queue. The same account cannot be connected twice (409).",
        "",
        "## Values",
        "- `channel`: `Zalo`, `Facebook`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/channels", async (
            [FromBody] CreateChannelAccountRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateChannelAccountCommand(
                request.Channel,
                request.ExternalId,
                request.Name,
                request.AppId,
                request.SecretKey,
                request.AccessToken,
                request.RefreshToken,
                request.QueueId);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(ChatPermissions.Setup.Create)
        .WithSummary("Chat_CreateChannelAccount")
        .WithDisplayName("Create Channel Account API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
