using System.Text.Json.Serialization;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Models;

public sealed record ZaloSendRequest(
    [property: JsonPropertyName("recipient")] ZaloRecipient Recipient,
    [property: JsonPropertyName("message")] ZaloTextMessage Message);

public sealed record ZaloRecipient(
    [property: JsonPropertyName("user_id")] string UserId);

public sealed record ZaloTextMessage(
    [property: JsonPropertyName("text")] string Text);
