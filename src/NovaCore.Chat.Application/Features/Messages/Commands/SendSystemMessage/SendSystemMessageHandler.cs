namespace NovaCore.Chat.Application.Features.Messages.Commands.SendSystemMessage;

public sealed class SendSystemMessageHandler(
    NoticePublisher notices) : ICommandHandler<SendSystemMessageCommand>
{
    public async Task Handle(
        SendSystemMessageCommand request,
        CancellationToken ct = default)
    {
        await notices.PostAsync(
            request.ConversationId,
            actorId: null,
            request.Content,
            ct);
    }
}
