using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Messages.Commands.SendMessage;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;
using NovaCore.Chat.Infrastructure.Realtime;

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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/conversations/{id:guid}/messages",
                async (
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
            .Produces<ApiResponse<MessageDto>>();
    }
}
