using System.Text.Json;

namespace NovaCore.Chat.Application.Webhooks.Zalo;

/// <summary>
/// Reads the loosely typed JSON bodies Zalo sends to the webhook
/// </summary>
internal static class ZaloPayload
{
    /// <summary>
    /// Parses a webhook body
    /// </summary>
    /// <param name="body">Raw request body</param>
    /// <returns>The document, or null when the body is not a JSON object</returns>
    public static JsonDocument? TryParse(string body)
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            return null;
        }

        if (document.RootElement.ValueKind == JsonValueKind.Object) return document;

        document.Dispose();
        return null;
    }

    /// <summary>
    /// Reads a child object
    /// </summary>
    /// <param name="parent">Element that holds the child</param>
    /// <param name="name">Property name</param>
    /// <returns>The child, or an empty element when it is missing</returns>
    public static JsonElement Child(
        JsonElement parent,
        string name)
    {
        var found = parent.ValueKind == JsonValueKind.Object
            && parent.TryGetProperty(name, out var child);

        return found ? parent.GetProperty(name) : default;
    }

    /// <summary>
    /// Reads a string or number property as text
    /// </summary>
    /// <param name="parent">Element that holds the property</param>
    /// <param name="name">Property name</param>
    /// <returns>The value as text, or an empty string when it is missing or of another kind</returns>
    public static string Read(
        JsonElement parent,
        string name)
    {
        if (parent.ValueKind != JsonValueKind.Object) return "";
        if (!parent.TryGetProperty(name, out var value)) return "";

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? "",
            JsonValueKind.Number => value.GetRawText(),
            _ => "",
        };
    }

    /// <summary>
    /// Reads an array of strings or numbers as texts
    /// </summary>
    /// <param name="parent">Element that holds the property</param>
    /// <param name="name">Property name</param>
    /// <returns>The values, empty when the property is missing or not an array</returns>
    public static string[] ReadList(
        JsonElement parent,
        string name)
    {
        var child = Child(parent, name);
        if (child.ValueKind != JsonValueKind.Array) return [];

        return child
            .EnumerateArray()
            .Select(x => x.ValueKind == JsonValueKind.String ? x.GetString() ?? "" : x.GetRawText())
            .Where(x => x != "")
            .ToArray();
    }
}
