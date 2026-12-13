namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateTag;

public sealed record CreateTagCommand(
    string Code,
    string Name,
    string? Color,
    int SortOrder) : ICommand<Guid>;
