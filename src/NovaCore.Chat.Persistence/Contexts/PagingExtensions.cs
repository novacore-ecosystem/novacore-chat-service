namespace NovaCore.Chat.Persistence.Contexts;

internal static class PagingExtensions
{
    private const int _maxPageSize = 100;

    /// <summary>
    /// Reads one page of an ordered query and the total count.
    /// </summary>
    /// <param name="query">Ordered query</param>
    /// <param name="page">Page number from one</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>The page</returns>
    internal static async Task<PaginatedResult<T>> ToPageAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var number = Math.Max(page, 1);
        var size = Math.Clamp(
            pageSize,
            1,
            _maxPageSize);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((number - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return PaginatedResult<T>.Create(
            items,
            number,
            size,
            totalCount);
    }
}
