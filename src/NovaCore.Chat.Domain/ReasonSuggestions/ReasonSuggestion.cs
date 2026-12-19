using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Domain.ReasonSuggestions;

public sealed class ReasonSuggestion : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Stable key callers use</summary>
    public ReasonCode Code { get; private set; } = null!;
    /// <summary>Whether customers are offered it</summary>
    public bool IsActive { get; private set; }
    /// <summary>Order in lists</summary>
    public int SortOrder { get; private set; }
    /// <summary>Text per language</summary>
    public ICollection<ReasonSuggestionText> Texts { get; private set; } = [];

    private ReasonSuggestion()
    {
    }

    /// <summary>
    /// Creates an active suggestion
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <returns>The suggestion</returns>
    public static ReasonSuggestion Create(
        ReasonCode code,
        int sortOrder = 0)
        => new()
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            IsActive = true,
            SortOrder = sortOrder,
        };

    /// <summary>
    /// Changes order and availability
    /// </summary>
    /// <param name="sortOrder">Order in lists</param>
    /// <param name="isActive">Is active</param>
    public void Update(
        int sortOrder,
        bool isActive)
    {
        SortOrder = sortOrder;
        IsActive = isActive;
    }

    /// <summary>
    /// Sets the texts, dropping languages that are not given
    /// </summary>
    /// <param name="texts">Text per language</param>
    public void SetTexts(IReadOnlyDictionary<string, string> texts)
    {
        if (texts.Count == 0)
            throw ExceptionFactory.EmptyCollection("A suggestion needs at least one text.");

        var dropped = Texts
            .Where(x => !texts.ContainsKey(x.Language.Value))
            .ToList();
        foreach (var text in dropped)
            Texts.Remove(text);

        foreach (var (language, value) in texts)
        {
            var languageCode = LanguageCode.Create(language);
            var existing = Texts.FirstOrDefault(x => x.Language == languageCode);
            if (existing is not null)
            {
                existing.Update(value);
                continue;
            }

            var added = ReasonSuggestionText.Create(
                Id,
                languageCode,
                value);
            Texts.Add(added);
        }
    }
}
