using NovaCore.Chat.Application.Features.Conversations.Commands.ChangeNotification;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.API.Endpoints.Conversations;

public sealed record ChangeNotificationRequest(
    NotificationMode Mode,
    DateTime? MutedUntil);

public sealed class ChangeNotificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Change Notification API",
        "",
        "## User story",
        "As a member, I choose how a conversation notifies me.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- `mutedUntil` is a UTC date-time and is optional.",
        "",
        "## Values",
        "- `mode`: `All` | `Mentions`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/conversations/{id:guid}/notification", async (
            [FromRoute] Guid id,
            [FromBody] ChangeNotificationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ChangeNotificationCommand(
                id,
                request.Mode,
                request.MutedUntil);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Conversations")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_ChangeNotification")
        .WithDisplayName("Change Notification API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
