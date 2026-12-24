using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Persistence.Contexts.Channels.Read;

public sealed class ChannelAccountReadService(ChatDbContext context)
    : IChannelAccountReadService, IPersistenceService
{
    public async Task<ChannelAccount?> FindActiveAsync(
        ContactChannel channel,
        string externalId,
        CancellationToken ct = default)
    {
        return await context.ChannelAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Channel == channel
                    && x.ExternalId == externalId
                    && x.IsActive,
                ct);
    }

    public async Task<ChannelAccount?> FindActiveByChannelAsync(
        ContactChannel channel,
        CancellationToken ct = default)
    {
        return await context.ChannelAccounts
            .AsNoTracking()
            .Where(x => x.Channel == channel && x.IsActive)
            .OrderBy(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<ChannelAccount?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.ChannelAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<ChannelAccount>> ListAsync(CancellationToken ct = default)
    {
        return await context.ChannelAccounts
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToArrayAsync(ct);
    }
}
