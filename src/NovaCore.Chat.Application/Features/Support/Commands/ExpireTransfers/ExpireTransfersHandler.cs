namespace NovaCore.Chat.Application.Features.Support.Commands.ExpireTransfers;

public sealed class ExpireTransfersHandler(
    IConversationWriteService conversationWriteService,
    IChatNotifier notifier,
    TimeProvider timeProvider) : ICommandHandler<ExpireTransfersCommand>
{
    public async Task Handle(
        ExpireTransfersCommand request,
        CancellationToken ct = default)
    {
        var startedAt = timeProvider.GetUtcNow().UtcDateTime;
        var conversation = await conversationWriteService.ExpireTransfersAsync(
            request.Id,
            ct);

        var expired = conversation.Transfers
            .Where(x => x.Status == TransferStatus.Expired && x.ResolvedAt >= startedAt)
            .ToList();
        foreach (var transfer in expired)
        {
            var dto = TransferDto.From(transfer);
            await notifier.NotifyAsync(
                [transfer.FromUserId, transfer.ToUserId],
                ChatEvents.TransferChanged,
                dto,
                ct);
        }
    }
}
