using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Domain.ReasonSuggestions;

public sealed class ReasonSuggestionText : BaseEntity, IAuditable
{
    /// <summary>Longest text.</summary>
    public const int MaxLength = 200;

    /// <summary>Suggestion translated.</summary>
    public Guid ReasonSuggestionId { get; private set; }
    /// <summary>Language of the text.</summary>
    public LanguageCode Language { get; private set; } = null!;
    /// <summary>Text shown to customers.</summary>
    public string Text { get; private set; } = string.Empty;

    private ReasonSuggestionText()
    {
    }

    /// <summary>
    /// Creates a translation.
    /// </summary>
    /// <param name="reasonSuggestionId">Reason suggestion id</param>
    /// <param name="language">Language</param>
    /// <param name="text">Text</param>
    /// <returns>The translation</returns>
    internal static ReasonSuggestionText Create(
        Guid reasonSuggestionId,
        LanguageCode language,
        string text)
    {
        var reasonText = new ReasonSuggestionText
        {
            ReasonSuggestionId = reasonSuggestionId,
            Language = language,
        };
        reasonText.Update(text);

        return reasonText;
    }

    /// <summary>
    /// Changes the wording.
    /// </summary>
    /// <param name="text">Text</param>
    internal void Update(string text)
        => Text = Guard.Required(
            text,
            MaxLength,
            "Text");
}
