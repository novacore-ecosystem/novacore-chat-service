using System.Text.RegularExpressions;

namespace NovaCore.Chat.Domain.RegexPatterns;

internal static partial class CodePattern
{
    /// <summary>
    /// Lowercase segments joined by dots, underscores or hyphens.
    /// </summary>
    /// <returns>The expression</returns>
    [GeneratedRegex(
        "^[a-z0-9]+([._-][a-z0-9]+)*$",
        RegexOptions.CultureInvariant,
        matchTimeoutMilliseconds: 250)]
    internal static partial Regex Value();
}
