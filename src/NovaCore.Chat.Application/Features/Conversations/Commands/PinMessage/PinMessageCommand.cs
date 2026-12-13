namespace NovaCore.Chat.Application.Features.Conversations.Commands.PinMessage;

public sealed record PinMessageCommand(
    Guid Id,
    Guid MessageId) : ICommand;
