using NovaCore.Chat.Application.Features.Support.Commands.StartSupportConversation;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed record StartSupportConversationRequest(
    string? QueueCode,
    string? Reason,
    MessageDraft? Message);

public sealed class StartSupportConversationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Start Support Conversation API",
        "",
        "## User story",
        "As a customer, I start a support conversation, optionally with a first message.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `queueCode` picks the queue; leave it empty for the default queue. An unavailable queue returns 400.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/support/conversations", async (
            [FromBody] StartSupportConversationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new StartSupportConversationCommand(
                request.QueueCode,
                request.Reason,
                request.Message);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Support")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_StartSupportConversation")
        .WithDisplayName("Start Support Conversation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
