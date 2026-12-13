using NovaCore.BuildingBlock.Contract.Chat.Events;

namespace NovaCore.Chat.Application.Features.Support.Commands.AcceptTransfer;

public sealed class AcceptTransferHandler(
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    NoticePublisher notices,
    IEventOutbox eventOutbox) : ICommandHandler<AcceptTransferCommand>
{
    public async Task Handle(
        AcceptTransferCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationWriteService.AcceptTransferAsync(
            request.Id,
            request.TransferId,
            actor.Id,
            ct);
        await notices.PostAsync(
            request.Id,
            actor.Id,
            $"assignee.changed:{actor.Id}",
            ct);

        var transfer = conversation.Transfers.First(x => x.Id == request.TransferId);
        var dto = TransferDto.From(transfer);
        await notifier.NotifyAsync(
            [transfer.FromUserId, transfer.ToUserId],
            ChatEvents.TransferChanged,
            dto,
            ct);
        var recipients = ConversationAccess.ActiveIds(conversation);
        var payload = new ConversationRefDto(conversation.Id);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.ConversationChanged,
            payload,
            ct);

        var integrationEvent = new ChatConversationAssignedIntegrationEvent(
            conversation.Id,
            conversation.ContactId,
            transfer.FromUserId,
            transfer.ToUserId);
        await eventOutbox.EnqueueAsync(integrationEvent, ct);
    }
}
