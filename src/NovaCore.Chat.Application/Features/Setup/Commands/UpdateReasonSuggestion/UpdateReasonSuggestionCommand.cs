namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateReasonSuggestion;

public sealed record UpdateReasonSuggestionCommand(
    Guid Id,
    int SortOrder,
    bool IsActive,
    Dictionary<string, string> Texts) : ICommand;
