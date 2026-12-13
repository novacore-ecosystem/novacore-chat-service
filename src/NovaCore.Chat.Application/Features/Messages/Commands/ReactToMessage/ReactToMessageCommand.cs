namespace NovaCore.Chat.Application.Features.Messages.Commands.ReactToMessage;

public sealed record ReactToMessageCommand(
    Guid Id,
    ReactionType Type) : ICommand;
