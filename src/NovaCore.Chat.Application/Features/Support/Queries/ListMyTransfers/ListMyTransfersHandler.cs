namespace NovaCore.Chat.Application.Features.Support.Queries.ListMyTransfers;

public sealed class ListMyTransfersHandler(
    IConversationReadService conversationReadService,
    IChatActor actor,
    TimeProvider timeProvider) : IQueryHandler<ListMyTransfersQuery, IReadOnlyList<TransferDto>>
{
    public async Task<IReadOnlyList<TransferDto>> Handle(
        ListMyTransfersQuery request,
        CancellationToken ct = default)
    {
        var transfers = await conversationReadService.ListPendingTransfersAsync(
            actor.Id,
            timeProvider.GetUtcNow().UtcDateTime,
            ct);
        var items = transfers
            .Select(TransferDto.From)
            .ToList();

        return items;
    }
}
