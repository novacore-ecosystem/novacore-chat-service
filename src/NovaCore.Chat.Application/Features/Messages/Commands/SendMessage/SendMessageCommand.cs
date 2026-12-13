namespace NovaCore.Chat.Application.Features.Messages.Commands.SendMessage;

public sealed record SendMessageCommand(
    Guid ConversationId,
    MessageDraft Draft) : ICommand<MessageDto>;
