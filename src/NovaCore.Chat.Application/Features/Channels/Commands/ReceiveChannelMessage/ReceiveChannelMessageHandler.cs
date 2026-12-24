using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Contract.Chat.Events;
using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelMessage;

public sealed class ReceiveChannelMessageHandler(
    IChannelAccountReadService accountReadService,
    IContactReadService contactReadService,
    IContactWriteService contactWriteService,
    ISupportSetupReadService setupReadService,
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IMessageWriteService messageWriteService,
    IChatNotifier notifier,
    IEventOutbox eventOutbox,
    IChannelMessageService channelService,
    ILogger<ReceiveChannelMessageHandler> logger) : ICommandHandler<ReceiveChannelMessageCommand, bool>
{
    public async Task<bool> Handle(
        ReceiveChannelMessageCommand request,
        CancellationToken ct = default)
    {
        var account = await accountReadService.FindActiveAsync(
            request.Channel,
            request.AccountExternalId,
            ct);
        if (account is null) return false;

        var contact = await EnsureContactAsync(account, request, ct);
        var conversationId = await EnsureConversationAsync(
            account,
            contact,
            ct);

        var draft = new MessageDraft(
            request.MessageId,
            MessageType.Text,
            request.Text);
        var sent = await messageWriteService.SendAsync(
            conversationId,
            contact.Id,
            SenderType.Guest,
            draft,
            ct);
        if (!sent.IsNew) return true;

        var recipients = ConversationAccess.ActiveIds(sent.Conversation);
        var message = MessageDto.From(sent.Message);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.MessageReceived,
            message,
            ct);
        await notifier.NotifyStaffAsync(
            ChatEvents.QueueChanged,
            new ConversationRefDto(conversationId),
            ct);

        var integrationEvent = new ChatMessageSentIntegrationEvent(
            sent.Message.ConversationId,
            sent.Message.Id,
            sent.Message.Sequence,
            sent.Message.SenderId,
            sent.Message.SenderType.ToString(),
            [.. recipients.Where(x => x != contact.Id)],
            []);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        return true;
    }

    /// <summary>
    /// Reads the customer of the platform, creating the contact the first time
    /// </summary>
    /// <param name="account">Account the customer wrote to</param>
    /// <param name="request">Incoming message</param>
    /// <returns>The contact</returns>
    private async Task<Contact> EnsureContactAsync(
        ChannelAccount account,
        ReceiveChannelMessageCommand request,
        CancellationToken ct)
    {
        var existing = await contactReadService.FindByExternalAsync(
            request.Channel,
            request.SenderExternalId,
            ct);
        if (existing is not null) return existing;

        var displayName = await ResolveNameAsync(
            account,
            request,
            ct);
        var contact = Contact.CreateExternal(
            request.Channel,
            request.SenderExternalId,
            displayName);
        await contactWriteService.AddAsync(contact, ct);

        return contact;
    }

    /// <summary>
    /// Finds the name of a new customer: the one sent with the message, else the profile on the channel, else the id
    /// </summary>
    /// <param name="account">Account the customer wrote to</param>
    /// <param name="request">Incoming message</param>
    /// <returns>The name to show</returns>
    private async Task<string> ResolveNameAsync(
        ChannelAccount account,
        ReceiveChannelMessageCommand request,
        CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.SenderName)) return request.SenderName;

        try
        {
            var profile = await channelService.GetUserProfileAsync(
                account,
                request.SenderExternalId,
                ct);

            return profile?.Name ?? request.SenderExternalId;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not read the profile of customer {CustomerId} on {Channel}",
                request.SenderExternalId,
                request.Channel);

            return request.SenderExternalId;
        }
    }

    /// <summary>
    /// Reads the open support conversation of the customer, starting one when there is none
    /// </summary>
    /// <param name="account">Account the customer wrote to</param>
    /// <param name="contact">Customer</param>
    /// <returns>Conversation id</returns>
    private async Task<Guid> EnsureConversationAsync(
        ChannelAccount account,
        Contact contact,
        CancellationToken ct)
    {
        var openId = await conversationReadService.FindOpenSupportIdAsync(contact.Id, ct);
        if (openId is not null) return openId.Value;

        var queues = await setupReadService.ListQueuesAsync(ct);
        var queue = queues.FirstOrDefault(x => x.IsActive && x.Id == account.QueueId)
            ?? queues.FirstOrDefault(x => x.IsActive && x.IsDefault)
            ?? throw new BadRequestException("The support queue is not available.");

        var conversation = Conversation.CreateSupport(
            contact.Id,
            contact.Id,
            ParticipantKind.Guest,
            queue.Id,
            account.Name);
        await conversationWriteService.AddAsync(conversation, ct);

        var integrationEvent = new ChatConversationCreatedIntegrationEvent(
            conversation.Id,
            conversation.Type.ToString(),
            [contact.Id]);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        return conversation.Id;
    }
}
