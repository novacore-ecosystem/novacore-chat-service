using NovaCore.Chat.Application.Abstractions.Channels;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// What each Zalo error code means to NovaCore; the one place to change when Zalo adds or moves a code
/// </summary>
public static class ZaloErrorMap
{
    /// <summary>Reason shown to staff for each code; codes not listed are unknown</summary>
    public static readonly IReadOnlyDictionary<int, ChannelFailureReason> Reasons = new Dictionary<int, ChannelFailureReason>
    {
        [ZaloErrorCodes.TokenInvalid] = ChannelFailureReason.NeedsReauthorization,
        [ZaloErrorCodes.TokenExpired] = ChannelFailureReason.NeedsReauthorization,
        [ZaloErrorCodes.AppDisabled] = ChannelFailureReason.NeedsReauthorization,
        [ZaloErrorCodes.ApiNotAuthorized] = ChannelFailureReason.NeedsReauthorization,
        [ZaloErrorCodes.RateLimited] = ChannelFailureReason.RateLimited,
        [ZaloErrorCodes.NoRecentInteraction] = ChannelFailureReason.OutsideMessagingWindow,
        [ZaloErrorCodes.InteractionExpired] = ChannelFailureReason.OutsideMessagingWindow,
        [ZaloErrorCodes.NotFollowing] = ChannelFailureReason.CustomerUnreachable,
        [ZaloErrorCodes.InvitationBlocked] = ChannelFailureReason.CustomerUnreachable,
        [ZaloErrorCodes.CustomerInactive] = ChannelFailureReason.CustomerUnreachable,
        [ZaloErrorCodes.MessageTypeRestricted] = ChannelFailureReason.CustomerUnreachable,
        [ZaloErrorCodes.ReceiveLimitReached] = ChannelFailureReason.CustomerUnreachable,
        [ZaloErrorCodes.InvalidParameter] = ChannelFailureReason.InvalidMessage,
        [ZaloErrorCodes.ParameterOverLimit] = ChannelFailureReason.InvalidMessage,
        [ZaloErrorCodes.MessageTypeNotSupported] = ChannelFailureReason.InvalidMessage,
        [ZaloErrorCodes.OutOfQuota] = ChannelFailureReason.QuotaOrBilling,
        [ZaloErrorCodes.PaymentAccountMissing] = ChannelFailureReason.QuotaOrBilling,
        [ZaloErrorCodes.PaymentAccountEmpty] = ChannelFailureReason.QuotaOrBilling,
    };

    /// <summary>Short meaning of the codes, used in log and error text</summary>
    public static readonly IReadOnlyDictionary<int, string> Descriptions = new Dictionary<int, string>
    {
        [ZaloErrorCodes.RateLimited] = "Rate limit reached",
        [ZaloErrorCodes.TokenInvalid] = "Access token is invalid",
        [ZaloErrorCodes.TokenExpired] = "Access token expired",
        [ZaloErrorCodes.NoRecentInteraction] = "Customer has not interacted in the past 7 days",
        [ZaloErrorCodes.InteractionExpired] = "Customer has not interacted or the interaction expired",
        [ZaloErrorCodes.MessageTypeNotSupported] = "Message type is invalid or not supported",
    };
}
