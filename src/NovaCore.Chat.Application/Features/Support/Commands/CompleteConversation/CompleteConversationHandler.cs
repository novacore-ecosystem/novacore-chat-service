using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Support.Commands.CompleteConversation;

public sealed class CompleteConversationHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    IEventOutbox eventOutbox) : ICommandHandler<CompleteConversationCommand>
{
    public async Task Handle(
        CompleteConversationCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAssignee(conversation, actor);

        var completed = await conversationWriteService.CompleteAsync(
            request.Id,
            actor.Id,
            ct);

        var recipients = ConversationAccess.ActiveIds(completed);
        var payload = new ConversationRefDto(completed.Id);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.ConversationChanged,
            payload,
            ct);
        await notifier.NotifyStaffAsync(
            ChatEvents.QueueChanged,
            payload,
            ct);

        var integrationEvent = new ChatConversationCompletedIntegrationEvent(
            completed.Id,
            completed.ContactId,
            actor.Id);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }
}
