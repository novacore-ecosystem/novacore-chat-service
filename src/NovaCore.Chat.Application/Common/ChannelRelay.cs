using Microsoft.Extensions.Logging;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Common;

/// <summary>
/// Forwards staff replies of a support conversation to the messaging platform the customer wrote from
/// </summary>
/// <remarks>
/// A refusal never fails the reply; it is shown to staff as a notice in the conversation, with the reason when the platform gave one.
/// Every refusal is logged with the platform code
/// </remarks>
public sealed class ChannelRelay(
    IContactReadService contactReadService,
    IChannelAccountReadService accountReadService,
    IChannelMessageService channelService,
    IMessageWriteService messageWriteService,
    NoticePublisher noticePublisher,
    ILogger<ChannelRelay> logger)
{
    /// <summary>Notice code written when the platform did not take the message</summary>
    public const string DeliveryFailedNotice = "channel.delivery-failed";

    /// <summary>
    /// Sends a reply to the customer when the conversation came from a messaging platform
    /// </summary>
    /// <param name="conversation">Conversation the reply belongs to</param>
    /// <param name="message">The reply</param>
    public async Task RelayAsync(
        Conversation conversation,
        Message message,
        CancellationToken ct = default)
    {
        var isReply = conversation.Type == ConversationType.Support
            && conversation.ContactId is not null
            && message.SenderType is SenderType.User or SenderType.Agent
            && message.Type == MessageType.Text;
        if (!isReply) return;

        var contact = await contactReadService.FindAsync(conversation.ContactId!.Value, ct);
        if (contact?.ExternalChannel is null || contact.ExternalId is null) return;

        var channel = contact.ExternalChannel.Value;
        var account = await accountReadService.FindActiveByChannelAsync(channel, ct);
        try
        {
            if (account is null)
                throw new InvalidOperationException("No active account.");

            var externalMessageId = await channelService.SendTextAsync(
                account,
                contact.ExternalId,
                message.Content,
                ct);
            await LinkAsync(
                message,
                externalMessageId,
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            var delivery = ex as ChannelDeliveryException;
            logger.LogWarning(ex, "Reply {MessageId} was not delivered through {Channel}. Reason: {Reason}. Code: {Code}",
                message.Id,
                channel,
                delivery?.Reason,
                delivery?.Code);
            await noticePublisher.PostAsync(
                conversation.Id,
                null,
                NoticeFor(channel, delivery),
                ct);
        }
    }

    /// <summary>
    /// Builds the notice code of a refusal; known reasons get their own code so staff can be told what to do
    /// </summary>
    /// <param name="channel">Channel the reply was sent through</param>
    /// <param name="delivery">The refusal, when the channel gave one</param>
    /// <returns>Notice code with the channel after a colon</returns>
    public static string NoticeFor(
        ContactChannel channel,
        ChannelDeliveryException? delivery)
    {
        var isKnown = delivery is not null && delivery.Reason != ChannelFailureReason.Unknown;
        var code = isKnown
            ? $"{DeliveryFailedNotice}.{ReasonCodes[delivery!.Reason]}"
            : DeliveryFailedNotice;

        return $"{code}:{channel}";
    }

    private static readonly Dictionary<ChannelFailureReason, string> ReasonCodes = new()
    {
        [ChannelFailureReason.NeedsReauthorization] = "reauthorize",
        [ChannelFailureReason.RateLimited] = "rate-limited",
        [ChannelFailureReason.OutsideMessagingWindow] = "outside-window",
        [ChannelFailureReason.CustomerUnreachable] = "unreachable",
        [ChannelFailureReason.InvalidMessage] = "invalid-message",
        [ChannelFailureReason.QuotaOrBilling] = "quota",
    };

    private async Task LinkAsync(
        Message message,
        string? externalMessageId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(externalMessageId)) return;

        try
        {
            await messageWriteService.LinkExternalMessageAsync(
                message.Id,
                externalMessageId,
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The customer already has the message; a missing link must not look like a failed delivery
            logger.LogWarning(ex, "Reply {MessageId} was delivered as {ExternalMessageId} but the id was not saved",
                message.Id,
                externalMessageId);
        }
    }
}
