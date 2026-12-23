using NovaCore.Chat.Application.Abstractions.Persistence.Conversations;
using NovaCore.Chat.Persistence.Contexts.Conversations.Repositories;

namespace NovaCore.Chat.Persistence.Contexts.Conversations.Write;

public sealed class ConversationWriteService(
    IConversationRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IConversationWriteService, IPersistenceService
{
    public async Task AddAsync(
        Conversation conversation,
        CancellationToken ct = default)
    {
        await repository.AddAsync(conversation, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<Conversation> RenameAsync(
        Guid id,
        string title,
        string? description,
        string? avatarUrl,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.Rename(
                title,
                description,
                avatarUrl),
            ct);
    }

    public async Task<Conversation> AddMembersAsync(
        Guid id,
        IReadOnlyCollection<Guid> userIds,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x =>
            {
                foreach (var userId in userIds)
                    x.AddMember(userId);
            },
            ct);
    }

    public async Task<Conversation> RemoveMemberAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.RemoveMember(userId),
            ct);
    }

    public async Task<Conversation> LeaveAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.Leave(userId),
            ct);
    }

    public async Task<Conversation> SetDeputyAsync(
        Guid id,
        Guid userId,
        bool isDeputy,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.SetDeputy(userId, isDeputy),
            ct);
    }

    public async Task<Conversation> TransferOwnershipAsync(
        Guid id,
        Guid ownerId,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.TransferOwnership(ownerId, userId),
            ct);
    }

    public async Task<Conversation> DissolveAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.Dissolve(),
            ct);
    }

    public async Task<Conversation> AcceptAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeSupport,
            x => x.Accept(userId),
            ct);
    }

    public async Task<ConversationTransfer> RequestTransferAsync(
        Guid id,
        Guid fromUserId,
        Guid toUserId,
        string? reason,
        TimeSpan lifetime,
        CancellationToken ct = default)
    {
        ConversationTransfer transfer = null!;
        await ChangeAsync(
            id,
            IncludeSupport,
            x => transfer = x.RequestTransfer(
                fromUserId,
                toUserId,
                reason,
                Now(),
                lifetime),
            ct);

        return transfer;
    }

    public async Task<Conversation> AcceptTransferAsync(
        Guid id,
        Guid transferId,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeSupport,
            x => x.AcceptTransfer(
                transferId,
                userId,
                Now()),
            ct);
    }

    public async Task<Conversation> RejectTransferAsync(
        Guid id,
        Guid transferId,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeSupport,
            x => x.RejectTransfer(
                transferId,
                userId,
                Now()),
            ct);
    }

    public async Task<Conversation> CancelTransferAsync(
        Guid id,
        Guid transferId,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeSupport,
            x => x.CancelTransfer(
                transferId,
                userId,
                Now()),
            ct);
    }

    public async Task<Conversation> ExpireTransfersAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeSupport,
            x => x.ExpireTransfers(Now()),
            ct);
    }

    public async Task<Conversation> CompleteAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeSupport,
            x => x.Complete(userId, Now()),
            ct);
    }

    public async Task RateAsync(
        Guid id,
        byte stars,
        string? comment,
        CancellationToken ct = default)
    {
        await ChangeAsync(
            id,
            query => query.Include(x => x.Rating),
            x => x.Rate(stars, comment),
            ct);
    }

    public async Task<Guid> AddNoteAsync(
        Guid id,
        Guid? authorId,
        string authorName,
        string content,
        bool isPinned,
        CancellationToken ct = default)
    {
        var noteId = Guid.Empty;
        await ChangeAsync(
            id,
            IncludeNotes,
            x => noteId = x.AddNote(
                authorId,
                authorName,
                content,
                isPinned).Id,
            ct);

        return noteId;
    }

    public async Task UpdateNoteAsync(
        Guid id,
        Guid noteId,
        Guid editorId,
        string content,
        bool isPinned,
        CancellationToken ct = default)
    {
        await ChangeAsync(
            id,
            IncludeNotes,
            x => x.UpdateNote(
                noteId,
                editorId,
                content,
                isPinned),
            ct);
    }

    public async Task RemoveNoteAsync(
        Guid id,
        Guid noteId,
        CancellationToken ct = default)
    {
        await ChangeAsync(
            id,
            IncludeNotes,
            x => x.RemoveNote(noteId),
            ct);
    }

    public async Task SetTagsAsync(
        Guid id,
        IReadOnlyCollection<Guid> tagIds,
        CancellationToken ct = default)
    {
        await ChangeAsync(
            id,
            query => query.Include(x => x.Tags),
            x => x.SetTags(tagIds),
            ct);
    }

    public async Task<Conversation> PinAsync(
        Guid id,
        Guid messageId,
        Guid userId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludePins,
            x => x.Pin(messageId, userId),
            ct);
    }

    public async Task<Conversation> UnpinAsync(
        Guid id,
        Guid messageId,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludePins,
            x => x.Unpin(messageId),
            ct);
    }

    public async Task<Conversation> MarkDeliveredAsync(
        Guid id,
        Guid participantId,
        long sequence,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.FindActive(participantId)?.MarkDelivered(
                Math.Min(sequence, x.LastMessageSequence)),
            ct);
    }

    public async Task<Conversation> MarkReadAsync(
        Guid id,
        Guid participantId,
        long sequence,
        CancellationToken ct = default)
    {
        return await ChangeAsync(
            id,
            IncludeMembers,
            x => x.FindActive(participantId)?.MarkRead(
                Math.Min(sequence, x.LastMessageSequence)),
            ct);
    }

    public async Task ChangeNotificationAsync(
        Guid id,
        Guid participantId,
        NotificationMode mode,
        DateTime? mutedUntil,
        CancellationToken ct = default)
    {
        await ChangeAsync(
            id,
            IncludeMembers,
            x => x.FindActive(participantId)?.ChangeNotification(
                mode,
                mutedUntil),
            ct);
    }

    /// <summary>
    /// Applies a change while the conversation is locked
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="include">Related data the change needs</param>
    /// <param name="change">Change</param>
    /// <returns>The changed conversation</returns>
    private async Task<Conversation> ChangeAsync(
        Guid id,
        Func<IQueryable<Conversation>, IQueryable<Conversation>> include,
        Action<Conversation> change,
        CancellationToken ct)
    {
        Conversation conversation = null!;
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                conversation = await repository.LockAsync(
                    id,
                    include,
                    ct);
                change(conversation);
            },
            ct: ct);

        return conversation;
    }

    /// <summary>
    /// Current time
    /// </summary>
    /// <returns>UTC time</returns>
    private DateTime Now() => timeProvider.GetUtcNow().UtcDateTime;

    /// <summary>
    /// Loads the participants
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    private static IQueryable<Conversation> IncludeMembers(
        IQueryable<Conversation> query)
        => query.Include(x => x.Participants);

    /// <summary>
    /// Loads what support actions change
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    private static IQueryable<Conversation> IncludeSupport(
        IQueryable<Conversation> query)
        => query
            .AsSplitQuery()
            .Include(x => x.Participants)
            .Include(x => x.Transfers)
            .Include(x => x.Assignments);

    /// <summary>
    /// Loads the notes
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    private static IQueryable<Conversation> IncludeNotes(
        IQueryable<Conversation> query)
        => query.Include(x => x.Notes);

    /// <summary>
    /// Loads the pins
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    private static IQueryable<Conversation> IncludePins(
        IQueryable<Conversation> query)
        => query
            .AsSplitQuery()
            .Include(x => x.Participants)
            .Include(x => x.Pins);
}
