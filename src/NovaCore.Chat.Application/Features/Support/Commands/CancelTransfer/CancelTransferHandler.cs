namespace NovaCore.Chat.Application.Features.Support.Commands.CancelTransfer;

public sealed class CancelTransferHandler(
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier) : ICommandHandler<CancelTransferCommand>
{
    public async Task Handle(
        CancelTransferCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationWriteService.CancelTransferAsync(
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
