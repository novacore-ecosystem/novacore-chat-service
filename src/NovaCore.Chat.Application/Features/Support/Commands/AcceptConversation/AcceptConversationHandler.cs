using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Support.Commands.AcceptConversation;

public sealed class AcceptConversationHandler(
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices,
    IEventOutbox eventOutbox) : ICommandHandler<AcceptConversationCommand>
{
    public async Task Handle(
        AcceptConversationCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationWriteService.AcceptAsync(
            request.Id,
            actor.Id,
            ct);
        await notices.PostAsync(
            request.Id,
            actor.Id,
            $"agent.joined:{actor.Id}",
            ct);

        var recipients = ConversationAccess.ActiveIds(conversation);
        var payload = new ConversationRefDto(conversation.Id);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.ConversationChanged,
            payload,
            ct);
        await notifier.NotifyStaffAsync(
            ChatEvents.QueueChanged,
            payload,
            ct);

        var integrationEvent = new ChatConversationAssignedIntegrationEvent(
            conversation.Id,
            conversation.ContactId,
            PreviousAssigneeId: null,
            actor.Id);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }
}
