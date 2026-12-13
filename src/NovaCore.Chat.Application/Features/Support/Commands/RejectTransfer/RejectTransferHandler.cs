namespace NovaCore.Chat.Application.Features.Support.Commands.RejectTransfer;

public sealed class RejectTransferHandler(
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<RejectTransferCommand>
{
    public async Task Handle(
        RejectTransferCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationWriteService.RejectTransferAsync(
            request.Id,
            request.TransferId,
            actor.Id,
            ct);

        var transfer = conversation.Transfers.First(x => x.Id == request.TransferId);
        var dto = TransferDto.From(transfer);
        await notifier.NotifyAsync(
            [transfer.FromUserId, transfer.ToUserId],
            ChatEvents.TransferChanged,
            dto,
            ct);
    }
}
