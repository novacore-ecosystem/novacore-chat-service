using NovaCore.Chat.Application.Features.Messages.Commands.SendMessage;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed record SendMessageRequest(
    string ClientMessageId,
    MessageType Type,
    string Content,
    MessageFormat Format = MessageFormat.PlainText,
    ReferenceType? ReferenceType = null,
    Guid? ReferenceMessageId = null,
    IReadOnlyList<NewAttachment>? Attachments = null,
    IReadOnlyList<NewMention>? Mentions = null);

public sealed class SendMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Send Message API",
        "",
        "## User story",
        "As a member, I send a message to a conversation.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- `clientMessageId` (max 100) is chosen by the client and returned with the message so the client can match it.",
        "- A mention must refer to a member of the conversation (400 otherwise). A reply or forward must refer to an existing message.",
        "",
        "## Values",
        "- `type`: `Text` | `Image` | `File` | `System`",
        "- `format`: `PlainText` | `Markdown`",
        "- `referenceType`: `Reply` | `Forward`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/conversations/{id:guid}/messages", async (
            [FromRoute] Guid id,
            [FromBody] SendMessageRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var draft = new MessageDraft(
                request.ClientMessageId,
                request.Type,
                request.Content,
                request.Format,
                request.ReferenceType,
                request.ReferenceMessageId,
                request.Attachments,
                request.Mentions);
            var command = new SendMessageCommand(id, draft);
            var message = await sender.Send(command, ct);
            return ApiResponse<MessageDto>.Ok(message);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_SendMessage")
        .WithDisplayName("Send Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<MessageDto>>();
    }
}
