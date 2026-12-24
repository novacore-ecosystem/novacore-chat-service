using System.Text.Json;

namespace NovaCore.Chat.Application.Features.Webhooks.Zalo;

/// <summary>
/// Text message a customer sent to a Zalo Official Account
/// </summary>
public sealed record ZaloTextEvent(
    string AccountId,
    string SenderId,
    string SenderName,
    string MessageId,
    string Text,
    string Timestamp)
{
    private const string _textEvent = "user_send_text";

    /// <summary>
    /// Reads a webhook body
    /// </summary>
    /// <param name="body">Raw request body</param>
    /// <returns>The event, or null when the body is not a text message of a customer</returns>
    public static ZaloTextEvent? Parse(string body)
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

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return null;
            if (Read(root, "event_name") != _textEvent) return null;

            var sender = Child(root, "sender");
            var recipient = Child(root, "recipient");
            var message = Child(root, "message");

            var accountId = Read(recipient, "id");
            var senderId = Read(sender, "id");
            var messageId = Read(message, "msg_id");
            var text = Read(message, "text");
            var isComplete = accountId != "" && senderId != "" && messageId != "" && text != "";
            if (!isComplete) return null;

            return new ZaloTextEvent(
                accountId,
                senderId,
                Read(sender, "display_name"),
                messageId,
                text,
                Read(root, "timestamp"));
        }
    }

    private static JsonElement Child(
        JsonElement parent,
        string name)
    {
        var found = parent.ValueKind == JsonValueKind.Object
            && parent.TryGetProperty(name, out var child);
        return found ? parent.GetProperty(name) : default;
    }

    private static string Read(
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
}
