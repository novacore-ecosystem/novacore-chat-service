namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

public sealed class ZaloOptions
{
    /// <summary>Host of the OA APIs</summary>
    public string ApiUrl { get; set; } = "https://openapi.zalo.me";
    /// <summary>Host of the token API</summary>
    public string OAuthUrl { get; set; } = "https://oauth.zaloapp.com";
    /// <summary>Time one call may take</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
    /// <summary>Retries after a rate-limit answer</summary>
    public int RateLimitRetries { get; set; } = 2;
    /// <summary>Wait before the first retry; doubles on each next</summary>
    public TimeSpan RateLimitDelay { get; set; } = TimeSpan.FromSeconds(1);
    /// <summary>How long before expiry the access token is renewed</summary>
    public TimeSpan TokenRenewMargin { get; set; } = TimeSpan.FromMinutes(30);
    /// <summary>How long the token state stays in the cache; short, so expiry is checked often</summary>
    public TimeSpan TokenCacheTtl { get; set; } = TimeSpan.FromMinutes(1);
    /// <summary>Longest wait for another instance that is renewing the same account</summary>
    public TimeSpan TokenLockTimeout { get; set; } = TimeSpan.FromSeconds(10);
}
