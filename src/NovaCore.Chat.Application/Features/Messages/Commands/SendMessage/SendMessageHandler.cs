using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Messages.Commands.SendMessage;

public sealed class SendMessageHandler(
    IConversationReadService conversationReadService,
    IMessageReadService messageReadService,
    IMessageWriteService messageWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    ChannelRelay channelRelay,
    IEventOutbox eventOutbox) : ICommandHandler<SendMessageCommand, MessageDto>
{
    public async Task<MessageDto> Handle(
        SendMessageCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.ConversationId,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.ConversationId);
        ConversationAccess.EnsureMember(conversation, actor);

        var draft = request.Draft;
        var namesOutsider = draft.Mentions?.Any(x => x.ParticipantId is not null && conversation.FindActive(
            x.ParticipantId.Value) is null);
        if (namesOutsider == true)
            throw new BadRequestException("Only members of the conversation can be mentioned.");

        if (draft.ReferenceMessageId is not null)
            await EnsureReferenceAsync(
                request.ConversationId,
                draft,
                ct);

        var senderType = actor.Kind == ParticipantKind.Guest
            ? SenderType.Guest
            : SenderType.User;
        var sent = await messageWriteService.SendAsync(
            request.ConversationId,
            actor.Id,
            senderType,
            draft,
            ct);
        var message = MessageDto.From(sent.Message);
        if (!sent.IsNew)
            return message;

        var recipients = ConversationAccess.ActiveIds(sent.Conversation);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.MessageReceived,
            message,
            ct);

        var mentioned = sent.Message.Mentions
            .Where(x => x.ParticipantId is not null)
            .Select(x => x.ParticipantId!.Value)
            .Distinct()
            .ToArray();
        var integrationEvent = new ChatMessageSentIntegrationEvent(
            sent.Message.ConversationId,
            sent.Message.Id,
            sent.Message.Sequence,
            sent.Message.SenderId,
            sent.Message.SenderType.ToString(),
            [.. recipients.Where(x => x != actor.Id)],
            mentioned);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
        await channelRelay.RelayAsync(
            sent.Conversation,
            sent.Message,
            ct);

        return message;
    }

    /// <summary>
    /// Stops answers to other conversations and copies of messages the sender cannot read
    /// </summary>
    /// <param name="conversationId">Conversation written to</param>
    /// <param name="draft">What is sent</param>
    private async Task EnsureReferenceAsync(
        Guid conversationId,
        MessageDraft draft,
        CancellationToken ct)
    {
        var referencedId = draft.ReferenceMessageId!.Value;
        var referenced = await messageReadService.FindAsync(referencedId, ct)
            ?? throw new NotFoundException(nameof(Message), referencedId);
        var source = await conversationReadService.FindAsync(
            referenced.ConversationId,
            ct);
        var isReadable = source?.FindActive(actor.Id) is not null;
        var isStray = draft.ReferenceType == ReferenceType.Reply && referenced.ConversationId != conversationId;
        var isInvalidReference = !isReadable
            || isStray
            || referenced.Status != MessageStatus.Active;
        if (isInvalidReference)
            throw new NotFoundException(nameof(Message), referencedId);
    }
}
