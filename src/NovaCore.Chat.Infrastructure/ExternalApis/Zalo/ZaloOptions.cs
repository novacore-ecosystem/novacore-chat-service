namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

public sealed class ZaloOptions
{
    /// <summary>Host of the OA APIs</summary>
    public string ApiUrl { get; set; } = "https://openapi.zalo.me";
    /// <summary>Time one call may take</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
    /// <summary>Retries after a rate-limit answer</summary>
    public int RateLimitRetries { get; set; } = 2;
    /// <summary>Wait before the first retry; doubles on each next</summary>
    public TimeSpan RateLimitDelay { get; set; } = TimeSpan.FromSeconds(1);
}
