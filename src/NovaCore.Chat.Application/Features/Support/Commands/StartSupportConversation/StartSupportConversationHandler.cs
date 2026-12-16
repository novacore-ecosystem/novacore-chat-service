using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Support.Commands.StartSupportConversation;

public sealed class StartSupportConversationHandler(
    IContactReadService contactReadService,
    IContactWriteService contactWriteService,
    ISupportSetupReadService setupReadService,
    IConversationWriteService conversationWriteService,
    IMessageWriteService messageWriteService,
    IChatActor actor,
    ICurrentUserService currentUser,
    IChatNotifier notifier,
    IEventOutbox eventOutbox) : ICommandHandler<StartSupportConversationCommand, Guid>
{
    public async Task<Guid> Handle(
        StartSupportConversationCommand request,
        CancellationToken ct = default)
    {
        var queues = await setupReadService.ListQueuesAsync(ct);
        var queue = string.IsNullOrWhiteSpace(request.QueueCode)
            ? queues.FirstOrDefault(x => x.IsDefault)
            : queues.FirstOrDefault(x => x.Code.Value == request.QueueCode
                .Trim()
                .ToLowerInvariant());
        if (queue is not { IsActive: true })
            throw new BadRequestException("The support queue is not available.");

        var contactId = actor.Kind == ParticipantKind.Guest
            ? actor.Id
            : await EnsureUserContactAsync(ct);
        var conversation = Conversation.CreateSupport(
            contactId,
            actor.Id,
            actor.Kind,
            queue.Id,
            request.Reason);
        await conversationWriteService.AddAsync(conversation, ct);

        if (request.Message is not null)
        {
            var senderType = actor.Kind == ParticipantKind.Guest
                ? SenderType.Guest
                : SenderType.User;
            await messageWriteService.SendAsync(
                conversation.Id,
                actor.Id,
                senderType,
                request.Message,
                ct);
        }

        var payload = new ConversationRefDto(conversation.Id);
        await notifier.NotifyStaffAsync(
            ChatEvents.QueueChanged,
            payload,
            ct);

        var integrationEvent = new ChatConversationCreatedIntegrationEvent(
            conversation.Id,
            conversation.Type.ToString(),
            [actor.Id]);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        return conversation.Id;
    }

    /// <summary>
    /// Reads the customer contact of the signed-in user, creating it the first time
    /// </summary>
    /// <returns>Contact id</returns>
    private async Task<Guid> EnsureUserContactAsync(CancellationToken ct)
    {
        var existing = await contactReadService.FindByUserIdAsync(actor.Id, ct);
        if (existing is not null)
            return existing.Id;

        var userName = currentUser.GetUserName();
        var displayName = string.IsNullOrWhiteSpace(userName)
            ? actor.Id.ToString()
            : userName;
        var contact = Contact.Create(displayName, userId: actor.Id);
        await contactWriteService.AddAsync(contact, ct);

        return contact.Id;
    }
}
