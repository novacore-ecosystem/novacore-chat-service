namespace NovaCore.Chat.Persistence.Contexts;

internal static class LikePattern
{
    /// <summary>
    /// Builds a pattern matching the text anywhere, taking wildcards literally.
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns>The pattern</returns>
    internal static string Contains(string text)
    {
        var escaped = text
            .Trim()
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_");

        return $"%{escaped}%";
    }
}
