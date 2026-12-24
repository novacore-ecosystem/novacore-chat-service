using NovaCore.Chat.Application.Abstractions.Channels;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Zalo refused or failed a call
/// </summary>
public sealed class ZaloApiException(
    int code,
    string message) : ChannelDeliveryException(
        ZaloErrorMap.Reasons.GetValueOrDefault(code, ChannelFailureReason.Unknown),
        code,
        message);
