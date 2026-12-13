namespace NovaCore.Chat.Application.Features.Conversations.Commands.MarkRead;

public sealed record MarkReadCommand(
    Guid Id,
    long Sequence) : ICommand;
