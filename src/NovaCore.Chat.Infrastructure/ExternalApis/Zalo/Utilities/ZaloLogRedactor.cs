using System.Text.RegularExpressions;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Utilities;

/// <summary>
/// Hides tokens and secrets in raw traffic before it is logged
/// </summary>
internal static partial class ZaloLogRedactor
{
    private const string _mask = "***";

    public static string Redact(string text)
    {
        var isJson = text.TrimStart().StartsWith('{');
        if (isJson) return JsonSecret().Replace(text, $"\"$1\":\"{_mask}\"");

        return FormSecret().Replace(text, $"$1={_mask}");
    }

    [GeneratedRegex("\"(access_token|refresh_token|secret_key)\"\\s*:\\s*\"[^\"]*\"", RegexOptions.IgnoreCase)]
    private static partial Regex JsonSecret();

    [GeneratedRegex("(access_token|refresh_token|secret_key|code)=[^&\\s]*", RegexOptions.IgnoreCase)]
    private static partial Regex FormSecret();
}
