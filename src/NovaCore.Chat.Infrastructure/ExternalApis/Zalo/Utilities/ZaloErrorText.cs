namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Utilities;

internal static class ZaloErrorText
{
    /// <summary>
    /// Builds the text of a refusal from the code and the message Zalo sent
    /// </summary>
    /// <param name="code">Error code</param>
    /// <param name="message">Message of Zalo</param>
    /// <returns>Text with the code first</returns>
    public static string Describe(
        int code,
        string? message)
    {
        var known = ZaloErrorCodes.Descriptions.GetValueOrDefault(code);
        var text = string.IsNullOrWhiteSpace(message) ? known : message;

        return $"Zalo error {code}: {text ?? "unknown"}";
    }
}
