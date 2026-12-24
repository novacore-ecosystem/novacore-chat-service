using System.Text.Json;
using System.Text.Json.Serialization;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Models;

/// <summary>
/// Answer of the token API; fields are read loosely because Zalo mixes strings and numbers
/// </summary>
public sealed class ZaloTokenAnswer
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }
    [JsonPropertyName("expires_in")]
    public JsonElement? ExpiresIn { get; set; }
    [JsonPropertyName("error")]
    public JsonElement? Error { get; set; }
    [JsonPropertyName("error_name")]
    public string? ErrorName { get; set; }
    [JsonPropertyName("error_reason")]
    public string? ErrorReason { get; set; }

    /// <summary>Lifetime of the access token in seconds, or null when absent</summary>
    public long? ExpiresInSeconds => ExpiresIn?.ValueKind switch
    {
        JsonValueKind.Number => ExpiresIn.Value.GetInt64(),
        JsonValueKind.String when long.TryParse(ExpiresIn.Value.GetString(), out var seconds) => seconds,
        _ => null,
    };
}
