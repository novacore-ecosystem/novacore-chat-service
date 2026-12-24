namespace NovaCore.Chat.Application.Abstractions.Persistence.Conversations;

public interface IConversationReadService
{
    /// <summary>
    /// Reads a conversation with its participants, pins and rating
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <returns>The conversation, or null</returns>
    Task<Conversation?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads a conversation with everything staff see: notes, labels and history
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <returns>The conversation, or null</returns>
    Task<Conversation?> FindSupportRecordAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the support conversation of a customer that is not closed
    /// </summary>
    /// <param name="contactId">Contact id</param>
    /// <returns>Its id, or null</returns>
    Task<Guid?> FindOpenSupportIdAsync(
        Guid contactId,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the direct conversation of a pair of users
    /// </summary>
    /// <param name="directKey">Key of the pair</param>
    /// <returns>Its id, or null</returns>
    Task<Guid?> FindDirectIdAsync(
        string directKey,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the conversations someone is in, latest activity first
    /// </summary>
    /// <param name="participantId">Participant</param>
    /// <param name="page">Page number from one</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of conversations</returns>
    Task<PaginatedResult<ConversationListRow>> ListForParticipantAsync(
        Guid participantId,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Searches support conversations; waiting ones come by priority then age
    /// </summary>
    /// <param name="search">Filters</param>
    /// <param name="page">Page number from one</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of conversations</returns>
    Task<PaginatedResult<Conversation>> SearchSupportAsync(
        SupportSearch search,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Lists conversations holding an invitation that ran out of time
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>A collection of conversation ids</returns>
    Task<IReadOnlyList<Guid>> ListWithOverdueTransfersAsync(
        DateTime now,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the invitations waiting for a user
    /// </summary>
    /// <param name="userId">Invited user</param>
    /// <param name="now">Current time</param>
    /// <returns>A collection of invitations</returns>
    Task<IReadOnlyList<ConversationTransfer>> ListPendingTransfersAsync(
        Guid userId,
        DateTime now,
        CancellationToken ct = default);
}
