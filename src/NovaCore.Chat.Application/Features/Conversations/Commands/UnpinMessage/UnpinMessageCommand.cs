namespace NovaCore.Chat.Application.Features.Conversations.Commands.UnpinMessage;

public sealed record UnpinMessageCommand(
    Guid Id,
    Guid MessageId) : ICommand;
