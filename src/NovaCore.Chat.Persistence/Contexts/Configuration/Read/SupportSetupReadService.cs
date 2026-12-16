using NovaCore.Chat.Application.Abstractions.Persistence.Configuration;
using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Configuration.Read;

public sealed class SupportSetupReadService(ChatDbContext context)
    : ISupportSetupReadService, IPersistenceService
{
    public async Task<IReadOnlyList<SupportQueue>> ListQueuesAsync(
        CancellationToken ct = default)
    {
        return await context.SupportQueues
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Tag>> ListTagsAsync(
        CancellationToken ct = default)
    {
        return await context.Tags
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ReasonSuggestion>> ListReasonSuggestionsAsync(
        CancellationToken ct = default)
    {
        return await context.ReasonSuggestions
            .AsNoTracking()
            .Include(x => x.Texts)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);
    }
}
