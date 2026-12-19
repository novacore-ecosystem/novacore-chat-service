using System.Text.RegularExpressions;

namespace NovaCore.Chat.Domain.Tags.ValueObjects;

public sealed partial class TagCode : StringValueObject
{
    /// <summary>Longest code</summary>
    public const int MaxLength = 100;

    private TagCode(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a code, lowercased
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The code</returns>
    public static TagCode Create(string? value)
    {
        if (!IsValid(value))
            throw ExceptionFactory.InvalidFormat($"Tag code must be lowercase segments of at most {MaxLength} characters.");

        return new TagCode(Normalize(value!));
    }

    /// <summary>
    /// Whether the text can be a code
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>True when usable</returns>
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = Normalize(value);

        return normalized.Length <= MaxLength && Pattern()
            .IsMatch(normalized);
    }

    /// <summary>
    /// Trims and lowercases
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The normalized text</returns>
    private static string Normalize(
        string value) => value.Trim().ToLowerInvariant();

    [GeneratedRegex(
        "^[a-z0-9]+([._-][a-z0-9]+)*$",
        RegexOptions.CultureInvariant,
        matchTimeoutMilliseconds: 250)]
    private static partial Regex Pattern();
}
