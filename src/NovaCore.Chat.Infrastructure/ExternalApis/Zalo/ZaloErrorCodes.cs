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
    /// <summary>A parameter is invalid</summary>
    public const int InvalidParameter = -201;
    /// <summary>A parameter is over its limit</summary>
    public const int ParameterOverLimit = -210;
    /// <summary>The quota of a feature is exhausted</summary>
    public const int OutOfQuota = -211;
    /// <summary>The customer does not follow the OA</summary>
    public const int NotFollowing = -213;
    /// <summary>The access token is invalid</summary>
    public const int TokenInvalid = -216;
    /// <summary>The customer blocked invitations from the OA</summary>
    public const int InvitationBlocked = -217;
    /// <summary>The per-customer receive limit was reached</summary>
    public const int ReceiveLimitReached = -218;
    /// <summary>The app was removed or disabled</summary>
    public const int AppDisabled = -219;
    /// <summary>The access token expired or was revoked</summary>
    public const int TokenExpired = -220;
    /// <summary>The OA did not grant the app this API</summary>
    public const int ApiNotAuthorized = -223;
    /// <summary>The customer is banned or inactive for over 45 days</summary>
    public const int CustomerInactive = -227;
    /// <summary>The customer has not interacted in the past 7 days</summary>
    public const int NoRecentInteraction = -230;
    /// <summary>The customer never interacted or the last interaction expired</summary>
    public const int InteractionExpired = -232;
    /// <summary>The message type is invalid or not supported</summary>
    public const int MessageTypeNotSupported = -233;
    /// <summary>The customer turned this message type off</summary>
    public const int MessageTypeRestricted = -244;
    /// <summary>The Zalo Cloud Account is not linked</summary>
    public const int PaymentAccountMissing = -320;
    /// <summary>The Zalo Cloud Account has no balance</summary>
    public const int PaymentAccountEmpty = -321;
}
