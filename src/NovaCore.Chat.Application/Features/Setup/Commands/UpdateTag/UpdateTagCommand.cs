namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateTag;

public sealed record UpdateTagCommand(
    Guid Id,
    string Name,
    string? Color,
    int SortOrder,
    bool IsActive) : ICommand;
