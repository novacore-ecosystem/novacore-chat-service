namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateQueue;

public sealed record UpdateQueueCommand(
    Guid Id,
    string Name,
    string? Description,
    int SortOrder,
    bool IsActive) : ICommand;
