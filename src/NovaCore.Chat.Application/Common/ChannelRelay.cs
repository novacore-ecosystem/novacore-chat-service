using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Common;

/// <summary>
/// Forwards staff replies of a support conversation to the messaging platform the customer wrote from
/// </summary>
/// <remarks>
/// A refusal never fails the reply; it is shown to staff as a notice in the conversation
/// </remarks>
public sealed class ChannelRelay(
    IContactReadService contactReadService,
    IChannelAccountReadService accountReadService,
    IChannelMessageService sender,
    NoticePublisher noticePublisher)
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

            await sender.SendTextAsync(
                account,
                contact.ExternalId,
                message.Content,
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await noticePublisher.PostAsync(
                conversation.Id,
                null,
                $"{DeliveryFailedNotice}:{channel}",
                ct);
        }
    }
}
