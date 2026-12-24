namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Fixed values that Zalo decides
/// </summary>
public static class ZaloConstants
{
    /// <summary>Header that carries the OA access token</summary>
    public const string AccessTokenHeader = "access_token";
    /// <summary>Prefix Zalo may put before the webhook signature</summary>
    public const string SignaturePrefix = "mac=";
    /// <summary>Longest text Zalo accepts in one message</summary>
    public const int MaxTextLength = 2000;
    /// <summary>Name of the HTTP client of the OA APIs</summary>
    public const string ClientName = "zalo-oa";
}
