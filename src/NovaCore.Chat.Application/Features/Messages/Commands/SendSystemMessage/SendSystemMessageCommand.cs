namespace NovaCore.Chat.Application.Features.Messages.Commands.SendSystemMessage;

public sealed record SendSystemMessageCommand(
    Guid ConversationId,
    string Content) : ICommand;
