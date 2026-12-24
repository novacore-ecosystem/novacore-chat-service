using System.Text.Json;

namespace NovaCore.Chat.Application.Webhooks.Zalo.Events.UserReceivedMessage;

/// <summary>
/// A message the Zalo Official Account sent reached the customer
/// </summary>
public sealed record OnZaloUserReceivedMessageEvent(
    string AccountId,
    string UserId,
    string MessageId,
    string Timestamp) : IWebhookEvent<OnZaloUserReceivedMessageEvent>
{
    public static ContactChannel Channel => ContactChannel.Zalo;

    public static string EventName => "user_received_message";

    public static OnZaloUserReceivedMessageEvent? Read(JsonElement root)
    {
        var accountId = ZaloPayload.Read(ZaloPayload.Child(root, "sender"), "id");
        var userId = ZaloPayload.Read(ZaloPayload.Child(root, "recipient"), "id");
        var messageId = ZaloPayload.Read(ZaloPayload.Child(root, "message"), "msg_id");
        var isComplete = accountId != "" && userId != "" && messageId != "";
        if (!isComplete) return null;

        return new OnZaloUserReceivedMessageEvent(
            accountId,
            userId,
            messageId,
            ZaloPayload.Read(root, "timestamp"));
    }
}
