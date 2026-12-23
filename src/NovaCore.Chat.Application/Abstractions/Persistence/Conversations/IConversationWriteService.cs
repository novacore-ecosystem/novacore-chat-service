namespace NovaCore.Chat.Application.Abstractions.Persistence.Conversations;

public interface IConversationWriteService
{
    /// <summary>
    /// Saves a new conversation
    /// </summary>
    /// <param name="conversation">Conversation</param>
    Task AddAsync(
        Conversation conversation,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the labels of a group
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="title">Title</param>
    /// <param name="description">Description</param>
    /// <param name="avatarUrl">Picture address</param>
    /// <returns>The conversation</returns>
    Task<Conversation> RenameAsync(
        Guid id,
        string title,
        string? description,
        string? avatarUrl,
        CancellationToken ct = default);

    /// <summary>
    /// Brings users into a group
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="userIds">Users</param>
    /// <returns>The conversation</returns>
    Task<Conversation> AddMembersAsync(
        Guid id,
        IReadOnlyCollection<Guid> userIds,
        CancellationToken ct = default);

    /// <summary>
    /// Takes someone out of a group
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="userId">User</param>
    /// <returns>The conversation</returns>
    Task<Conversation> RemoveMemberAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Lets someone walk out of a group
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="userId">User</param>
    /// <returns>The conversation</returns>
    Task<Conversation> LeaveAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Appoints or dismisses a deputy
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="userId">User</param>
    /// <param name="isDeputy">Is deputy</param>
    /// <returns>The conversation</returns>
    Task<Conversation> SetDeputyAsync(
        Guid id,
        Guid userId,
        bool isDeputy,
        CancellationToken ct = default);

    /// <summary>
    /// Hands a group to another member
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="ownerId">Current owner</param>
    /// <param name="userId">New owner</param>
    /// <returns>The conversation</returns>
    Task<Conversation> TransferOwnershipAsync(
        Guid id,
        Guid ownerId,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Closes a group
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <returns>The conversation</returns>
    Task<Conversation> DissolveAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Gives a waiting conversation to a staff member; only one caller can win
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="userId">Staff member</param>
    /// <returns>The conversation</returns>
    Task<Conversation> AcceptAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Invites a staff member to take over
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="fromUserId">Assignee</param>
    /// <param name="toUserId">Invited user</param>
    /// <param name="reason">Why</param>
    /// <param name="lifetime">How long the invitation lives</param>
    /// <returns>The invitation</returns>
    Task<ConversationTransfer> RequestTransferAsync(
        Guid id,
        Guid fromUserId,
        Guid toUserId,
        string? reason,
        TimeSpan lifetime,
        CancellationToken ct = default);

    /// <summary>
    /// Moves ownership to the invited user
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="transferId">Invitation id</param>
    /// <param name="userId">Invited user</param>
    /// <returns>The conversation</returns>
    Task<Conversation> AcceptTransferAsync(
        Guid id,
        Guid transferId,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Turns an invitation down
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="transferId">Invitation id</param>
    /// <param name="userId">Invited user</param>
    /// <returns>The conversation</returns>
    Task<Conversation> RejectTransferAsync(
        Guid id,
        Guid transferId,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Withdraws an invitation
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="transferId">Invitation id</param>
    /// <param name="userId">Sender</param>
    /// <returns>The conversation</returns>
    Task<Conversation> CancelTransferAsync(
        Guid id,
        Guid transferId,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Ends invitations that ran out of time
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <returns>The conversation</returns>
    Task<Conversation> ExpireTransfersAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Marks a support conversation done
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="userId">Assignee</param>
    /// <returns>The conversation</returns>
    Task<Conversation> CompleteAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Stores the opinion of the customer
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="stars">Stars</param>
    /// <param name="comment">Comment</param>
    Task RateAsync(
        Guid id,
        byte stars,
        string? comment,
        CancellationToken ct = default);

    /// <summary>
    /// Adds a staff note
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="authorId">Author; none for a bot</param>
    /// <param name="authorName">Author name</param>
    /// <param name="content">Text</param>
    /// <param name="isPinned">Is pinned</param>
    /// <returns>Id of the note</returns>
    Task<Guid> AddNoteAsync(
        Guid id,
        Guid? authorId,
        string authorName,
        string content,
        bool isPinned,
        CancellationToken ct = default);

    /// <summary>
    /// Changes a staff note
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="noteId">Note id</param>
    /// <param name="editorId">Editor</param>
    /// <param name="content">Text</param>
    /// <param name="isPinned">Is pinned</param>
    Task UpdateNoteAsync(
        Guid id,
        Guid noteId,
        Guid editorId,
        string content,
        bool isPinned,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a staff note
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="noteId">Note id</param>
    Task RemoveNoteAsync(
        Guid id,
        Guid noteId,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the labels
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="tagIds">Tags</param>
    Task SetTagsAsync(
        Guid id,
        IReadOnlyCollection<Guid> tagIds,
        CancellationToken ct = default);

    /// <summary>
    /// Pins a message
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="messageId">Message id</param>
    /// <param name="userId">Who pins</param>
    /// <returns>The conversation</returns>
    Task<Conversation> PinAsync(
        Guid id,
        Guid messageId,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Takes a pinned message down
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="messageId">Message id</param>
    /// <returns>The conversation</returns>
    Task<Conversation> UnpinAsync(
        Guid id,
        Guid messageId,
        CancellationToken ct = default);

    /// <summary>
    /// Moves the delivery mark of a participant, never past the newest message
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="participantId">Participant</param>
    /// <param name="sequence">Message number</param>
    /// <returns>The conversation</returns>
    Task<Conversation> MarkDeliveredAsync(
        Guid id,
        Guid participantId,
        long sequence,
        CancellationToken ct = default);

    /// <summary>
    /// Moves the read mark of a participant, never past the newest message
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="participantId">Participant</param>
    /// <param name="sequence">Message number</param>
    /// <returns>The conversation</returns>
    Task<Conversation> MarkReadAsync(
        Guid id,
        Guid participantId,
        long sequence,
        CancellationToken ct = default);

    /// <summary>
    /// Chooses how a conversation notifies a participant
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="participantId">Participant</param>
    /// <param name="mode">Mode</param>
    /// <param name="mutedUntil">Silent until</param>
    Task ChangeNotificationAsync(
        Guid id,
        Guid participantId,
        NotificationMode mode,
        DateTime? mutedUntil,
        CancellationToken ct = default);
}
