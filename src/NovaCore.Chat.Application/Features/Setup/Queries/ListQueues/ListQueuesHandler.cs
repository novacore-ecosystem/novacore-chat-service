namespace NovaCore.Chat.Application.Features.Setup.Queries.ListQueues;

public sealed class ListQueuesHandler(
    ISupportSetupReadService setupReadService) : IQueryHandler<ListQueuesQuery, IReadOnlyList<QueueDto>>
{
    public async Task<IReadOnlyList<QueueDto>> Handle(
        ListQueuesQuery request,
        CancellationToken ct = default)
    {
        var records = await setupReadService.ListQueuesAsync(ct);
        var items = records
            .Select(QueueDto.From)
            .ToList();

        return items;
    }
}
