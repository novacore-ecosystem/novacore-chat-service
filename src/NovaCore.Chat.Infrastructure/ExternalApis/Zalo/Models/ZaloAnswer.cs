using System.Text.Json.Serialization;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Models;

public class ZaloAnswer
{
    /// <summary>Zero on success</summary>
    [JsonPropertyName("error")]
    public int Error { get; set; }
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}

public sealed class ZaloSendAnswer : ZaloAnswer
{
    [JsonPropertyName("data")]
    public ZaloSendData? Data { get; set; }
}

public sealed class ZaloSendData
{
    [JsonPropertyName("message_id")]
    public string? MessageId { get; set; }
}

public sealed class ZaloUserDetailAnswer : ZaloAnswer
{
    [JsonPropertyName("data")]
    public ZaloUserDetail? Data { get; set; }
}

public sealed class ZaloUserDetail
{
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }
    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }
}
