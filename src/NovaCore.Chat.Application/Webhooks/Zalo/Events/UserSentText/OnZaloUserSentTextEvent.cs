using System.Text.Json;

namespace NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSentText;

/// <summary>
/// Text message a customer sent to a Zalo Official Account
/// </summary>
public sealed record OnZaloUserSentTextEvent(
    string AccountId,
    string SenderId,
    string SenderName,
    string MessageId,
    string Text,
    string Timestamp) : IWebhookEvent<OnZaloUserSentTextEvent>
{
    public static ContactChannel Channel => ContactChannel.Zalo;

    public static string EventName => "user_send_text";

    public static OnZaloUserSentTextEvent? Read(JsonElement root)
    {
        var sender = ZaloPayload.Child(root, "sender");
        var recipient = ZaloPayload.Child(root, "recipient");
        var message = ZaloPayload.Child(root, "message");

        var accountId = ZaloPayload.Read(recipient, "id");
        var senderId = ZaloPayload.Read(sender, "id");
        var messageId = ZaloPayload.Read(message, "msg_id");
        var text = ZaloPayload.Read(message, "text");
        var isComplete = accountId != "" && senderId != "" && messageId != "" && text != "";
        if (!isComplete) return null;

        return new OnZaloUserSentTextEvent(
            accountId,
            senderId,
            ZaloPayload.Read(sender, "display_name"),
            messageId,
            text,
            ZaloPayload.Read(root, "timestamp"));
    }
}
