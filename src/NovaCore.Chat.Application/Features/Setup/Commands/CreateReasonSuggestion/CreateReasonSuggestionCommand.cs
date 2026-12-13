namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateReasonSuggestion;

public sealed record CreateReasonSuggestionCommand(
    string Code,
    int SortOrder,
    Dictionary<string, string> Texts) : ICommand<Guid>;
