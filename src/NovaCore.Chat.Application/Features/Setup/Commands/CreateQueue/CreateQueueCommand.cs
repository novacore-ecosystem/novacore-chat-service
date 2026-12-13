namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateQueue;

public sealed record CreateQueueCommand(
    string Code,
    string Name,
    string? Description,
    int SortOrder) : ICommand<Guid>;
