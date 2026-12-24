using NovaCore.Chat.Application.Abstractions.Persistence.Conversations;

namespace NovaCore.Chat.Persistence.Contexts.Conversations.Read;

public sealed class ConversationReadService(ChatDbContext context)
    : IConversationReadService, IPersistenceService
{
    public async Task<Conversation?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Conversations
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Participants)
            .Include(x => x.Pins)
            .Include(x => x.Rating)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Conversation?> FindSupportRecordAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Conversations
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Participants)
            .Include(x => x.Transfers)
            .Include(x => x.Assignments)
            .Include(x => x.Notes)
            .Include(x => x.Tags)
            .Include(x => x.Rating)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Guid?> FindOpenSupportIdAsync(
        Guid contactId,
        CancellationToken ct = default)
    {
        return await context.Conversations
            .Where(x => x.Type == ConversationType.Support
                && x.ContactId == contactId
                && x.Status != ConversationStatus.Closed)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Guid?> FindDirectIdAsync(
        string directKey,
        CancellationToken ct = default)
    {
        return await context.Conversations
            .Where(x => x.DirectKey == directKey)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PaginatedResult<ConversationListRow>> ListForParticipantAsync(
        Guid participantId,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var memberships = await context
            .Set<ConversationParticipant>()
            .AsNoTracking()
            .Where(x => x.ParticipantId == participantId && x.Status == ParticipantStatus.Active)
            .Join(
                context.Conversations,
                x => x.ConversationId,
                x => x.Id,
                (membership, conversation) => new { membership, conversation })
            .OrderByDescending(x => x.conversation.LastActivityAt)
            .ThenBy(x => x.conversation.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);

        var ids = memberships.Items
            .Select(x => x.conversation.Id)
            .ToList();
        var lastMessages = await ReadLastMessagesAsync(ids, ct);
        var peers = await ReadPeersAsync(
            ids,
            participantId,
            ct);

        var rows = memberships.Items
            .Select(x => new ConversationListRow(
                x.conversation,
                x.membership,
                lastMessages.GetValueOrDefault(x.conversation.Id),
                peers.TryGetValue(x.conversation.Id, out var peerId)
                    ? peerId
                    : null))
            .ToList();

        return PaginatedResult<ConversationListRow>.Create(
            rows,
            memberships.PageNumber,
            memberships.PageSize,
            memberships.TotalCount);
    }

    public async Task<PaginatedResult<Conversation>> SearchSupportAsync(
        SupportSearch search,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = context.Conversations
            .AsNoTracking()
            .Where(x => x.Type == ConversationType.Support);
        if (search.Status is not null)
            query = query.Where(x => x.Status == search.Status);
        if (search.QueueId is not null)
            query = query.Where(x => x.QueueId == search.QueueId);
        if (search.AssigneeId is not null)
            query = query.Where(x => x.AssigneeId == search.AssigneeId);
        if (search.ContactId is not null)
            query = query.Where(x => x.ContactId == search.ContactId);
        if (search.TagId is not null)
            query = query.Where(x => x.Tags.Any(tag => tag.TagId == search.TagId));

        // Priority is stored as text, so its rank has to be spelled out
        var ordered = search.Status == ConversationStatus.Queued
            ? query
                .OrderByDescending(x => x.Priority == ConversationPriority.Urgent
                    ? 4
                    : x.Priority == ConversationPriority.High ? 3
                    : x.Priority == ConversationPriority.Normal ? 2
                    : 1)
                .ThenBy(x => x.CreatedAt)
            : query
                .OrderByDescending(x => x.LastActivityAt)
                .ThenBy(x => x.Id);

        return await ordered.ToPageAsync(
            page,
            pageSize,
            ct);
    }

    public async Task<IReadOnlyList<ConversationTransfer>> ListPendingTransfersAsync(
        Guid userId,
        DateTime now,
        CancellationToken ct = default)
    {
        return await context
            .Set<ConversationTransfer>()
            .AsNoTracking()
            .Where(x => x.ToUserId == userId && x.Status == TransferStatus.Pending && x.ExpiresAt > now)
            .OrderBy(x => x.RequestedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Guid>> ListWithOverdueTransfersAsync(
        DateTime now,
        CancellationToken ct = default)
    {
        return await context
            .Set<ConversationTransfer>()
            .Where(x => x.Status == TransferStatus.Pending && x.ExpiresAt <= now)
            .Select(x => x.ConversationId)
            .Distinct()
            .ToListAsync(ct);
    }

    /// <summary>
    /// Reads the newest message of each conversation
    /// </summary>
    /// <param name="conversationIds">Conversations</param>
    /// <returns>Messages by conversation id</returns>
    private async Task<Dictionary<Guid, Message>> ReadLastMessagesAsync(
        IReadOnlyCollection<Guid> conversationIds,
        CancellationToken ct)
    {
        return await context.Messages
            .AsNoTracking()
            .Where(x => conversationIds.Contains(x.ConversationId))
            .Where(x => context.Conversations.Any(c => c.Id == x.ConversationId && c.LastMessageSequence == x.Sequence))
            .ToDictionaryAsync(x => x.ConversationId, ct);
    }

    /// <summary>
    /// Reads the other person of each direct conversation
    /// </summary>
    /// <param name="conversationIds">Conversations</param>
    /// <param name="participantId">Reader</param>
    /// <returns>Participant ids by conversation id</returns>
    private async Task<Dictionary<Guid, Guid>> ReadPeersAsync(
        IReadOnlyCollection<Guid> conversationIds,
        Guid participantId,
        CancellationToken ct)
    {
        return await context
            .Set<ConversationParticipant>()
            .Where(x => conversationIds.Contains(x.ConversationId) && x.ParticipantId != participantId)
            .Where(x => context.Conversations.Any(c => c.Id == x.ConversationId && c.Type == ConversationType.Direct))
            .ToDictionaryAsync(
                x => x.ConversationId,
                x => x.ParticipantId,
                ct);
    }
}
