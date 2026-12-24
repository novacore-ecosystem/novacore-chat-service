namespace NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;

/// <summary>
/// Moves the delivered or read mark of a customer who got or read replies on a messaging channel
/// </summary>
/// <remarks>
/// Messages the channel names but NovaCore does not know, such as those typed in the channel's own tool, are skipped
/// </remarks>
public sealed class ReceiveChannelReceiptHandler(
    IContactReadService contactReadService,
    IMessageReadService messageReadService,
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatNotifier notifier) : ICommandHandler<ReceiveChannelReceiptCommand>
{
    public async Task Handle(
        ReceiveChannelReceiptCommand request,
        CancellationToken ct = default)
    {
        var contact = await contactReadService.FindByExternalAsync(
            request.Channel,
            request.UserExternalId,
            ct);
        if (contact is null) return;

        var messages = await messageReadService.ListByExternalIdsAsync(
            request.ExternalMessageIds,
            ct);
        var marks = messages
            .GroupBy(x => x.ConversationId)
            .Select(g => (ConversationId: g.Key, Sequence: g.Max(x => x.Sequence)))
            .ToArray();

        foreach (var mark in marks)
        {
            await MarkAsync(
                contact,
                mark.ConversationId,
                mark.Sequence,
                request.Kind,
                ct);
        }
    }

    /// <summary>
    /// Moves one conversation mark of the customer and tells the members
    /// </summary>
    /// <param name="contact">Customer</param>
    /// <param name="conversationId">Conversation</param>
    /// <param name="sequence">Newest message the customer got or read</param>
    /// <param name="kind">Which mark moves</param>
    private async Task MarkAsync(
        Contact contact,
        Guid conversationId,
        long sequence,
        ChannelReceiptKind kind,
        CancellationToken ct)
    {
        var conversation = await conversationReadService.FindAsync(conversationId, ct);
        var isMember = conversation?.FindActive(contact.Id) is not null;
        if (!isMember) return;

        var changed = kind == ChannelReceiptKind.Read
            ? await conversationWriteService.MarkReadAsync(
                conversationId,
                contact.Id,
                sequence,
                ct)
            : await conversationWriteService.MarkDeliveredAsync(
                conversationId,
                contact.Id,
                sequence,
                ct);

        var participant = changed.FindActive(contact.Id)!;
        var receipt = new ReceiptDto(
            changed.Id,
            contact.Id,
            participant.LastDeliveredSequence,
            participant.LastReadSequence);
        await notifier.NotifyAsync(
            ConversationAccess.ActiveIds(changed),
            ChatEvents.ReceiptUpdated,
            receipt,
            ct);
    }
}
