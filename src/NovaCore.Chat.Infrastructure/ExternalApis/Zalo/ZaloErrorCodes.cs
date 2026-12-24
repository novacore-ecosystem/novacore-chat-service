namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Codes of the error field in Zalo answers
/// </summary>
public static class ZaloErrorCodes
{
    /// <summary>Request succeeded</summary>
    public const int Success = 0;
    /// <summary>The app or the OA called the API too often</summary>
    public const int RateLimited = -32;
    /// <summary>The access token is invalid</summary>
    public const int TokenInvalid = -216;
    /// <summary>The access token expired</summary>
    public const int TokenExpired = -220;
    /// <summary>The customer is outside the allowed messaging window</summary>
    public const int OutsideMessagingWindow = -233;

    /// <summary>Short meaning of the codes NovaCore reacts to</summary>
    public static readonly IReadOnlyDictionary<int, string> Descriptions = new Dictionary<int, string>
    {
        [RateLimited] = "Rate limit reached",
        [TokenInvalid] = "Access token is invalid",
        [TokenExpired] = "Access token expired",
        [OutsideMessagingWindow] = "Message type is invalid or not supported",
    };
}
