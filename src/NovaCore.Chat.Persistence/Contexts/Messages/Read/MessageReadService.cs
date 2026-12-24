using NovaCore.Chat.Application.Abstractions.Persistence.Messages;

namespace NovaCore.Chat.Persistence.Contexts.Messages.Read;

public sealed class MessageReadService(ChatDbContext context)
    : IMessageReadService, IPersistenceService
{
    private const int _maxLimit = 200;

    public async Task<Message?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await WithDetails(context.Messages)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IReadOnlyList<Message>> ListAsync(
        Guid conversationId,
        Guid readerId,
        long? beforeSequence,
        long? afterSequence,
        int limit,
        CancellationToken ct = default)
    {
        var query = WithDetails(context.Messages)
            .Where(x => x.ConversationId == conversationId)
            .Where(x => !context.HiddenMessages.Any(h => h.MessageId == x.Id && h.ParticipantId == readerId));
        if (beforeSequence is not null)
            query = query.Where(x => x.Sequence < beforeSequence);
        if (afterSequence is not null)
            query = query.Where(x => x.Sequence > afterSequence);

        // Catching up reads forward from a position, history reads backward from the newest
        var isForward = afterSequence is not null;
        var ordered = isForward
            ? query.OrderBy(x => x.Sequence)
            : query.OrderByDescending(x => x.Sequence);
        var messages = await ordered
            .Take(Math.Clamp(
                limit,
                1,
                _maxLimit))
            .ToListAsync(ct);

        if (!isForward)
            messages.Reverse();

        return messages;
    }

    public async Task<IReadOnlyList<Message>> ListChangedAsync(
        Guid participantId,
        DateTime since,
        int limit,
        CancellationToken ct = default)
    {
        return await WithDetails(context.Messages)
            .Where(x => x.UpdatedAt > since)
            .Where(x => context
                .Set<ConversationParticipant>()
                .Any(p => p.ConversationId == x.ConversationId
                    && p.ParticipantId == participantId
                    && p.Status == ParticipantStatus.Active))
            .Where(x => !context.HiddenMessages.Any(h => h.MessageId == x.Id && h.ParticipantId == participantId))
            .OrderBy(x => x.UpdatedAt)
            .ThenBy(x => x.Id)
            .Take(Math.Clamp(
                limit,
                1,
                _maxLimit))
            .ToListAsync(ct);
    }

    /// <summary>
    /// Loads what a message is shown with
    /// </summary>
    /// <param name="query">Query of messages</param>
    /// <returns>The query</returns>
    public async Task<IReadOnlyList<Message>> ListByExternalIdsAsync(
        IReadOnlyCollection<string> externalMessageIds,
        CancellationToken ct = default)
    {
        return await context.Messages
            .AsNoTracking()
            .Where(x => x.ExternalMessageId != null && externalMessageIds.Contains(x.ExternalMessageId))
            .ToArrayAsync(ct);
    }

    private static IQueryable<Message> WithDetails(IQueryable<Message> query)
        => query
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Attachments)
            .Include(x => x.Mentions)
            .Include(x => x.Reactions);
}
