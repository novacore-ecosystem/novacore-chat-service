namespace NovaCore.Chat.Application.Features.Setup.Queries.ListTags;

public sealed class ListTagsHandler(
    ISupportSetupReadService setupReadService) : IQueryHandler<ListTagsQuery, IReadOnlyList<TagDto>>
{
    public async Task<IReadOnlyList<TagDto>> Handle(
        ListTagsQuery request,
        CancellationToken ct = default)
    {
        var records = await setupReadService.ListTagsAsync(ct);
        var items = records
            .Select(TagDto.From)
            .ToList();

        return items;
    }
}
