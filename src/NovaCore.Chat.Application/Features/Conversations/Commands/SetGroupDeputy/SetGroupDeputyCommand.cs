namespace NovaCore.Chat.Application.Features.Conversations.Commands.SetGroupDeputy;

public sealed record SetGroupDeputyCommand(
    Guid Id,
    Guid UserId,
    bool IsDeputy) : ICommand;
