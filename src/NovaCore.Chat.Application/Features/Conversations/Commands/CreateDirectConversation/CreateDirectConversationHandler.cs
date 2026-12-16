using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Conversations.Commands.CreateDirectConversation;

public sealed class CreateDirectConversationHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    IEventOutbox eventOutbox) : ICommandHandler<CreateDirectConversationCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateDirectConversationCommand request,
        CancellationToken ct = default)
    {
        var directKey = Conversation.ToDirectKey(actor.Id, request.OtherUserId);
        var existingId = await conversationReadService.FindDirectIdAsync(
            directKey,
            ct);
        if (existingId is not null)
            return existingId.Value;

        var conversation = Conversation.CreateDirect(
            actor.Id,
            request.OtherUserId);
        await conversationWriteService.AddAsync(conversation, ct);

        var recipients = ConversationAccess.ActiveIds(conversation);
        var payload = new ConversationRefDto(conversation.Id);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.ConversationChanged,
            payload,
            ct);

        var integrationEvent = new ChatConversationCreatedIntegrationEvent(
            conversation.Id,
            conversation.Type.ToString(),
            [.. recipients]);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);

        return conversation.Id;
    }
}
