namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record QueueDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    bool IsActive,
    bool IsDefault,
    int SortOrder)
{
    public static QueueDto From(SupportQueue queue)
        => new(
            queue.Id,
            queue.Code.Value,
            queue.Name,
            queue.Description,
            queue.IsActive,
            queue.IsDefault,
            queue.SortOrder);
}

public sealed record TagDto(
    Guid Id,
    string Code,
    string Name,
    string Color,
    bool IsActive,
    int SortOrder)
{
    public static TagDto From(Tag tag)
        => new(
            tag.Id,
            tag.Code.Value,
            tag.Name,
            tag.Color,
            tag.IsActive,
            tag.SortOrder);
}

public sealed record ReasonSuggestionDto(
    Guid Id,
    string Code,
    bool IsActive,
    int SortOrder,
    IReadOnlyDictionary<string, string> Texts)
{
    public static ReasonSuggestionDto From(ReasonSuggestion suggestion)
    {
        var texts = suggestion.Texts
            .ToDictionary(x => x.Language.Value, x => x.Text);

        return new ReasonSuggestionDto(
            suggestion.Id,
            suggestion.Code.Value,
            suggestion.IsActive,
            suggestion.SortOrder,
            texts);
    }
}
