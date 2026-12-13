namespace NovaCore.Chat.Application.Features.Setup.Queries.ListReasonSuggestions;

public sealed class ListReasonSuggestionsHandler(
    ISupportSetupReadService setupReadService) : IQueryHandler<ListReasonSuggestionsQuery, IReadOnlyList<ReasonSuggestionDto>>
{
    public async Task<IReadOnlyList<ReasonSuggestionDto>> Handle(
        ListReasonSuggestionsQuery request,
        CancellationToken ct = default)
    {
        var records = await setupReadService.ListReasonSuggestionsAsync(ct);
        var items = records
            .Where(x => !request.ActiveOnly || x.IsActive)
            .Select(ReasonSuggestionDto.From)
            .ToList();

        return items;
    }
}
