using System.Text.Json;

namespace NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSeenMessage;

/// <summary>
/// Customer read messages the Zalo Official Account sent
/// </summary>
public sealed record OnZaloUserSeenMessageEvent(
    string AccountId,
    string UserId,
    IReadOnlyList<string> MessageIds,
    string Timestamp) : IWebhookEvent<OnZaloUserSeenMessageEvent>
{
    public static ContactChannel Channel => ContactChannel.Zalo;

    public static string EventName => "user_seen_message";

    public static OnZaloUserSeenMessageEvent? Read(JsonElement root)
    {
        var accountId = ZaloPayload.Read(ZaloPayload.Child(root, "sender"), "id");
        var userId = ZaloPayload.Read(ZaloPayload.Child(root, "recipient"), "id");
        var messageIds = ZaloPayload.ReadList(ZaloPayload.Child(root, "message"), "msg_ids");
        var isComplete = accountId != "" && userId != "" && messageIds.Length > 0;
        if (!isComplete) return null;

        return new OnZaloUserSeenMessageEvent(
            accountId,
            userId,
            messageIds,
            ZaloPayload.Read(root, "timestamp"));
    }
}
