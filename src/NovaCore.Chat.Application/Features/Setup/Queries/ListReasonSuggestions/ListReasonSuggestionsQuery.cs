namespace NovaCore.Chat.Application.Features.Setup.Queries.ListReasonSuggestions;

public sealed record ListReasonSuggestionsQuery(
    bool ActiveOnly) : IQuery<IReadOnlyList<ReasonSuggestionDto>>;
