using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Conversations.Commands.CreateGroupConversation;

public sealed class CreateGroupConversationHandler(
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices,
    IEventOutbox eventOutbox) : ICommandHandler<CreateGroupConversationCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateGroupConversationCommand request,
        CancellationToken ct = default)
    {
        var conversation = Conversation.CreateGroup(
            actor.Id,
            request.Title,
            request.MemberIds);
        await conversationWriteService.AddAsync(conversation, ct);
        await notices.PostAsync(
            conversation.Id,
            actor.Id,
            "group.created",
            ct);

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
