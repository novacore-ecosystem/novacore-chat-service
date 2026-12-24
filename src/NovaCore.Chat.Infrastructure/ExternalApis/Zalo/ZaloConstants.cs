namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Fixed values that Zalo decides
/// </summary>
public static class ZaloConstants
{
    /// <summary>Header that carries the OA access token</summary>
    public const string AccessTokenHeader = "access_token";
    /// <summary>Header that carries the application secret on token calls</summary>
    public const string SecretKeyHeader = "secret_key";
    /// <summary>Grant type that renews an access token</summary>
    public const string RefreshGrantType = "refresh_token";
    /// <summary>Prefix Zalo may put before the webhook signature</summary>
    public const string SignaturePrefix = "mac=";
    /// <summary>Longest text Zalo accepts in one message</summary>
    public const int MaxTextLength = 2000;
    /// <summary>Lifetime of an access token when the answer does not say</summary>
    public static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromHours(25);
    /// <summary>Name of the HTTP client of the OA APIs</summary>
    public const string ClientName = "zalo-oa";
}
