using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.Domain.Conversations;

public sealed class Conversation : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest title</summary>
    public const int MaxTitleLength = 200;
    /// <summary>Longest description</summary>
    public const int MaxDescriptionLength = 1000;
    /// <summary>Longest picture address</summary>
    public const int MaxAvatarUrlLength = 1000;
    /// <summary>Longest support reason</summary>
    public const int MaxReasonLength = 500;
    /// <summary>Most people in a group</summary>
    public const int MaxMembers = 1000;
    /// <summary>Most pinned messages</summary>
    public const int MaxPins = 50;

    /// <summary>Kind of conversation</summary>
    public ConversationType Type { get; private set; }
    /// <summary>Whether it waits, runs or is finished</summary>
    public ConversationStatus Status { get; private set; }
    /// <summary>Name of a group</summary>
    public string Title { get; private set; } = string.Empty;
    /// <summary>What a group is about</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Picture of a group</summary>
    public string AvatarUrl { get; private set; } = string.Empty;
    /// <summary>Key that keeps one direct conversation per pair of users</summary>
    public string? DirectKey { get; private set; }
    /// <summary>Customer served by a support conversation</summary>
    public Guid? ContactId { get; private set; }
    /// <summary>Queue the support conversation belongs to</summary>
    public Guid? QueueId { get; private set; }
    /// <summary>Staff member who owns the support conversation</summary>
    public Guid? AssigneeId { get; private set; }
    /// <summary>Order in the queue</summary>
    public ConversationPriority Priority { get; private set; }
    /// <summary>Why the customer asked for help</summary>
    public string Reason { get; private set; } = string.Empty;
    /// <summary>Number of the newest message</summary>
    public long LastMessageSequence { get; private set; }
    /// <summary>When something last happened</summary>
    public DateTime LastActivityAt { get; private set; }
    /// <summary>When the conversation was finished</summary>
    public DateTime? ClosedAt { get; private set; }
    /// <summary>People in the conversation, present and past</summary>
    public ICollection<ConversationParticipant> Participants { get; private set; } = [];
    /// <summary>Invitations to take over</summary>
    public ICollection<ConversationTransfer> Transfers { get; private set; } = [];
    /// <summary>History of who owned it</summary>
    public ICollection<ConversationAssignment> Assignments { get; private set; } = [];
    /// <summary>Notes of the staff</summary>
    public ICollection<ConversationNote> Notes { get; private set; } = [];
    /// <summary>Labels of the staff</summary>
    public ICollection<ConversationTag> Tags { get; private set; } = [];
    /// <summary>Pinned messages</summary>
    public ICollection<PinnedMessage> Pins { get; private set; } = [];
    /// <summary>Opinion of the customer</summary>
    public ConversationRating? Rating { get; private set; }

    private Conversation()
    {
    }

    #region Creation

    // The three ways a conversation starts

    /// <summary>
    /// Starts a conversation between two users
    /// </summary>
    /// <param name="userId">User who starts it</param>
    /// <param name="otherUserId">The other user</param>
    /// <returns>The conversation</returns>
    public static Conversation CreateDirect(
        Guid userId,
        Guid otherUserId)
    {
        if (userId == otherUserId)
            throw ExceptionFactory.InvalidState("A direct conversation needs two different users.");

        var conversation = CreateOpen(ConversationType.Direct);
        conversation.DirectKey = ToDirectKey(userId, otherUserId);
        conversation.Join(userId, ParticipantKind.User);
        conversation.Join(otherUserId, ParticipantKind.User);

        return conversation;
    }

    /// <summary>
    /// Starts a group owned by its creator
    /// </summary>
    /// <param name="ownerId">Creator</param>
    /// <param name="title">Title</param>
    /// <param name="memberIds">Users invited</param>
    /// <returns>The conversation</returns>
    public static Conversation CreateGroup(
        Guid ownerId,
        string title,
        IEnumerable<Guid> memberIds)
    {
        var conversation = CreateOpen(ConversationType.Group);
        conversation.Title = Guard.Required(
            title,
            MaxTitleLength,
            "Title");
        conversation.Join(
            ownerId,
            ParticipantKind.User,
            ParticipantRole.Owner);

        var others = memberIds
            .Where(x => x != ownerId)
            .Distinct()
            .ToList();
        foreach (var memberId in others)
            conversation.AddMember(memberId);

        return conversation;
    }

    /// <summary>
    /// Puts a customer in line for support
    /// </summary>
    /// <param name="contactId">Customer contact</param>
    /// <param name="participantId">User id of the customer, or the contact id of a guest</param>
    /// <param name="kind">Whether the customer is a user or a guest</param>
    /// <param name="queueId">Queue</param>
    /// <param name="reason">Why help is needed</param>
    /// <param name="priority">Priority</param>
    /// <returns>The conversation</returns>
    public static Conversation CreateSupport(
        Guid contactId,
        Guid participantId,
        ParticipantKind kind,
        Guid queueId,
        string? reason,
        ConversationPriority priority = ConversationPriority.Normal)
    {
        var conversation = CreateOpen(ConversationType.Support);
        conversation.Status = ConversationStatus.Queued;
        conversation.ContactId = contactId;
        conversation.QueueId = queueId;
        conversation.Priority = priority;
        conversation.Reason = Guard.Optional(
            reason,
            MaxReasonLength,
            "Reason");
        conversation.Join(participantId, kind);

        return conversation;
    }

    /// <summary>
    /// Key shared by both orders of a pair of users
    /// </summary>
    /// <param name="userId">One user</param>
    /// <param name="otherUserId">The other user</param>
    /// <returns>The key</returns>
    public static string ToDirectKey(
        Guid userId,
        Guid otherUserId)
        => userId.CompareTo(otherUserId) < 0
            ? $"{userId:N}:{otherUserId:N}"
            : $"{otherUserId:N}:{userId:N}";

    /// <summary>
    /// Builds the parts every conversation starts with
    /// </summary>
    /// <param name="type">Kind</param>
    /// <returns>The conversation</returns>
    private static Conversation CreateOpen(ConversationType type)
        => new()
        {
            Id = Guid.CreateVersion7(),
            Type = type,
            Status = ConversationStatus.Open,
            Priority = ConversationPriority.Normal,
            LastActivityAt = DateTime.UtcNow,
        };

    #endregion

    /// <summary>
    /// Takes the position of the next message
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>The position</returns>
    public long Advance(DateTime now)
    {
        EnsureNotClosed();
        LastActivityAt = now;

        return ++LastMessageSequence;
    }

    #region Membership

    // Who is in the conversation and what role they hold

    /// <summary>
    /// Finds someone who is currently in the conversation
    /// </summary>
    /// <param name="participantId">User or guest contact id</param>
    /// <returns>The participant, or null</returns>
    public ConversationParticipant? FindActive(Guid participantId)
        => Participants.FirstOrDefault(x => x.ParticipantId == participantId && x.IsActive);

    /// <summary>
    /// Changes the labels of a group
    /// </summary>
    /// <param name="title">Title</param>
    /// <param name="description">Description</param>
    /// <param name="avatarUrl">Picture address</param>
    public void Rename(
        string title,
        string? description,
        string? avatarUrl)
    {
        EnsureGroup();

        Title = Guard.Required(
            title,
            MaxTitleLength,
            "Title");
        Description = Guard.Optional(
            description,
            MaxDescriptionLength,
            "Description");
        AvatarUrl = Guard.Optional(
            avatarUrl,
            MaxAvatarUrlLength,
            "Avatar address");
    }

    /// <summary>
    /// Brings a user into a group, again if they were there before
    /// </summary>
    /// <param name="userId">User</param>
    public void AddMember(Guid userId)
    {
        EnsureGroup();
        if (FindActive(userId) is not null) return;

        if (Participants.Count(x => x.IsActive) >= MaxMembers)
            throw ExceptionFactory.InvalidState($"A group holds at most {MaxMembers} people.");

        Join(userId, ParticipantKind.User);
    }

    /// <summary>
    /// Takes someone out of a group
    /// </summary>
    /// <param name="userId">User</param>
    public void RemoveMember(Guid userId)
    {
        EnsureGroup();
        var participant = GetActive(userId);
        if (participant.Role == ParticipantRole.Owner)
            throw ExceptionFactory.InvalidState("The owner cannot be removed.");

        participant.End(ParticipantStatus.Removed);
    }

    /// <summary>
    /// Lets someone walk out of a group; the last one out closes it
    /// </summary>
    /// <param name="userId">User</param>
    public void Leave(Guid userId)
    {
        EnsureGroup();
        var participant = GetActive(userId);
        var isAlone = Participants.Count(x => x.IsActive) == 1;
        if (participant.Role == ParticipantRole.Owner && !isAlone)
            throw ExceptionFactory.InvalidState("Hand the group to someone else before leaving.");

        participant.End(ParticipantStatus.Left);
        if (isAlone)
            Close();
    }

    /// <summary>
    /// Appoints or dismisses a deputy
    /// </summary>
    /// <param name="userId">User</param>
    /// <param name="isDeputy">Is deputy</param>
    public void SetDeputy(
        Guid userId,
        bool isDeputy)
    {
        EnsureGroup();
        var participant = GetActive(userId);
        if (participant.Role == ParticipantRole.Owner)
            throw ExceptionFactory.InvalidState("The owner cannot be a deputy.");

        participant.ChangeRole(
            isDeputy
                ? ParticipantRole.Deputy
                : ParticipantRole.Member);
    }

    /// <summary>
    /// Hands the group to another member; the previous owner becomes a member
    /// </summary>
    /// <param name="ownerId">Current owner</param>
    /// <param name="userId">New owner</param>
    public void TransferOwnership(
        Guid ownerId,
        Guid userId)
    {
        EnsureGroup();
        var owner = GetActive(ownerId);
        var successor = GetActive(userId);
        if (owner.Role != ParticipantRole.Owner || owner == successor)
            throw ExceptionFactory.InvalidState("Only the owner can hand the group to another member.");

        owner.ChangeRole(ParticipantRole.Member);
        successor.ChangeRole(ParticipantRole.Owner);
    }

    /// <summary>
    /// Closes a group for everyone
    /// </summary>
    public void Dissolve()
    {
        EnsureGroup();
        Close();
    }

    #endregion

    #region Support

    // Queue acceptance, transfers, completion and the history they leave

    /// <summary>
    /// Gives a waiting conversation to a staff member
    /// </summary>
    /// <param name="userId">Staff member</param>
    public void Accept(Guid userId)
    {
        EnsureSupport();
        if (Status != ConversationStatus.Queued)
            throw ExceptionFactory.InvalidStatus("The conversation is no longer waiting.");

        Status = ConversationStatus.Open;
        AssignTo(userId);
        Record(
            AssignmentAction.Acceptance,
            AssignmentOutcome.Accepted,
            userId,
            previousAssigneeId: null,
            newAssigneeId: userId);
    }

    /// <summary>
    /// Invites another staff member to take over; ownership stays until they accept
    /// </summary>
    /// <param name="fromUserId">Current assignee</param>
    /// <param name="toUserId">Invited user</param>
    /// <param name="reason">Why</param>
    /// <param name="now">Current time</param>
    /// <param name="lifetime">How long the invitation lives</param>
    /// <returns>The invitation</returns>
    public ConversationTransfer RequestTransfer(
        Guid fromUserId,
        Guid toUserId,
        string? reason,
        DateTime now,
        TimeSpan lifetime)
    {
        EnsureAssignee(fromUserId);
        if (fromUserId == toUserId)
            throw ExceptionFactory.InvalidState("A conversation cannot be transferred to its own assignee.");

        ExpireTransfers(now);
        if (Transfers.Any(x => x.Status == TransferStatus.Pending))
            throw ExceptionFactory.InvalidState("Another invitation is still waiting.");

        var transfer = ConversationTransfer.Create(
            Id,
            fromUserId,
            toUserId,
            reason,
            now,
            now.Add(lifetime));
        Transfers.Add(transfer);

        return transfer;
    }

    /// <summary>
    /// Moves ownership to the invited user
    /// </summary>
    /// <param name="transferId">Invitation id</param>
    /// <param name="userId">Invited user</param>
    /// <param name="now">Current time</param>
    public void AcceptTransfer(
        Guid transferId,
        Guid userId,
        DateTime now)
    {
        var transfer = GetAnswerable(transferId, now);
        if (transfer.ToUserId != userId)
            throw ExceptionFactory.InvalidState("Only the invited user can accept.");

        transfer.Resolve(TransferStatus.Accepted, now);
        FindActive(transfer.FromUserId)?.End(ParticipantStatus.Left);
        AssignTo(userId);
        Record(
            AssignmentAction.Transfer,
            AssignmentOutcome.Accepted,
            userId,
            transfer.FromUserId,
            userId,
            transfer.Reason);
    }

    /// <summary>
    /// Turns an invitation down
    /// </summary>
    /// <param name="transferId">Invitation id</param>
    /// <param name="userId">Invited user</param>
    /// <param name="now">Current time</param>
    public void RejectTransfer(
        Guid transferId,
        Guid userId,
        DateTime now)
    {
        var transfer = GetAnswerable(transferId, now);
        if (transfer.ToUserId != userId)
            throw ExceptionFactory.InvalidState("Only the invited user can reject.");

        EndTransfer(
            transfer,
            TransferStatus.Rejected,
            AssignmentOutcome.Rejected,
            userId,
            now);
    }

    /// <summary>
    /// Withdraws an invitation
    /// </summary>
    /// <param name="transferId">Invitation id</param>
    /// <param name="userId">Sender</param>
    /// <param name="now">Current time</param>
    public void CancelTransfer(
        Guid transferId,
        Guid userId,
        DateTime now)
    {
        var transfer = GetAnswerable(transferId, now);
        if (transfer.FromUserId != userId)
            throw ExceptionFactory.InvalidState("Only the sender can cancel.");

        EndTransfer(
            transfer,
            TransferStatus.Cancelled,
            AssignmentOutcome.Cancelled,
            userId,
            now);
    }

    /// <summary>
    /// Ends invitations that ran out of time
    /// </summary>
    /// <param name="now">Current time</param>
    /// <returns>Number of invitations ended</returns>
    public int ExpireTransfers(DateTime now)
    {
        var overdue = Transfers
            .Where(x => x.Status == TransferStatus.Pending && x.ExpiresAt <= now)
            .ToList();
        foreach (var transfer in overdue)
        {
            EndTransfer(
                transfer,
                TransferStatus.Expired,
                AssignmentOutcome.Expired,
                actorId: null,
                now);
        }

        return overdue.Count;
    }

    /// <summary>
    /// Marks the conversation done; nothing can be said afterwards
    /// </summary>
    /// <param name="userId">Assignee</param>
    /// <param name="now">Current time</param>
    public void Complete(
        Guid userId,
        DateTime now)
    {
        EnsureAssignee(userId);

        var pending = Transfers
            .Where(x => x.Status == TransferStatus.Pending)
            .ToList();
        foreach (var transfer in pending)
        {
            EndTransfer(
                transfer,
                TransferStatus.Cancelled,
                AssignmentOutcome.Cancelled,
                userId,
                now);
        }

        Record(
            AssignmentAction.Completion,
            AssignmentOutcome.Completed,
            userId,
            previousAssigneeId: userId,
            newAssigneeId: userId);
        Close();
    }

    /// <summary>
    /// Stores the opinion of the customer about a finished conversation
    /// </summary>
    /// <param name="stars">Stars from one to five</param>
    /// <param name="comment">Comment</param>
    public void Rate(
        byte stars,
        string? comment)
    {
        EnsureSupport();
        if (Status != ConversationStatus.Closed)
            throw ExceptionFactory.InvalidStatus("Only a finished conversation can be rated.");

        if (Rating is not null)
            throw ExceptionFactory.Duplicate("The conversation was already rated.");

        Rating = ConversationRating.Create(
            Id,
            stars,
            comment);
    }

    #endregion

    #region Staff notes and labels

    // Kept by staff and never shown to the customer

    /// <summary>
    /// Adds a note
    /// </summary>
    /// <param name="authorId">Author; none for a bot</param>
    /// <param name="authorName">Author name</param>
    /// <param name="content">Text</param>
    /// <param name="isPinned">Is pinned</param>
    /// <returns>The note</returns>
    public ConversationNote AddNote(
        Guid? authorId,
        string authorName,
        string content,
        bool isPinned)
    {
        var note = ConversationNote.Create(
            Id,
            authorId,
            authorName,
            content,
            isPinned);
        Notes.Add(note);

        return note;
    }

    /// <summary>
    /// Changes a note
    /// </summary>
    /// <param name="noteId">Note id</param>
    /// <param name="editorId">Editor</param>
    /// <param name="content">Text</param>
    /// <param name="isPinned">Is pinned</param>
    public void UpdateNote(
        Guid noteId,
        Guid editorId,
        string content,
        bool isPinned)
        => GetNote(noteId).Update(
            editorId,
            content,
            isPinned);

    /// <summary>
    /// Removes a note
    /// </summary>
    /// <param name="noteId">Note id</param>
    public void RemoveNote(Guid noteId) => Notes.Remove(GetNote(noteId));

    /// <summary>
    /// Replaces the labels
    /// </summary>
    /// <param name="tagIds">Tag ids</param>
    public void SetTags(IReadOnlyCollection<Guid> tagIds)
    {
        var dropped = Tags
            .Where(x => !tagIds.Contains(x.TagId))
            .ToList();
        foreach (var tag in dropped)
            Tags.Remove(tag);

        var added = tagIds
            .Distinct()
            .Where(x => Tags.All(y => y.TagId != x))
            .Select(x => ConversationTag.Create(Id, x))
            .ToList();
        foreach (var tag in added)
            Tags.Add(tag);
    }

    #endregion

    #region Pins

    // Messages kept on top of the conversation

    /// <summary>
    /// Pins a message
    /// </summary>
    /// <param name="messageId">Message id</param>
    /// <param name="userId">Who pins</param>
    public void Pin(
        Guid messageId,
        Guid userId)
    {
        EnsureNotClosed();
        if (Pins.Any(x => x.MessageId == messageId)) return;

        if (Pins.Count >= MaxPins)
            throw ExceptionFactory.InvalidState($"A conversation holds at most {MaxPins} pinned messages.");

        var pin = PinnedMessage.Create(
            Id,
            messageId,
            userId);
        Pins.Add(pin);
    }

    /// <summary>
    /// Takes a pinned message down
    /// </summary>
    /// <param name="messageId">Message id</param>
    public void Unpin(Guid messageId)
    {
        EnsureNotClosed();
        var pin = Pins.FirstOrDefault(x => x.MessageId == messageId);
        if (pin is not null)
            Pins.Remove(pin);
    }

    #endregion

    #region Guards

    // Checks shared by the behaviors above

    /// <summary>
    /// Stops changes to a finished conversation
    /// </summary>
    public void EnsureNotClosed()
    {
        if (Status == ConversationStatus.Closed)
            throw ExceptionFactory.InvalidStatus("The conversation is closed.");
    }

    /// <summary>
    /// Stops group actions on other conversations
    /// </summary>
    private void EnsureGroup()
    {
        if (Type != ConversationType.Group)
            throw ExceptionFactory.InvalidState("Only groups support this.");

        EnsureNotClosed();
    }

    /// <summary>
    /// Stops support actions on other conversations
    /// </summary>
    private void EnsureSupport()
    {
        if (Type != ConversationType.Support)
            throw ExceptionFactory.InvalidState("Only support conversations support this.");
    }

    /// <summary>
    /// Stops users who do not own the conversation
    /// </summary>
    /// <param name="userId">User id</param>
    private void EnsureAssignee(Guid userId)
    {
        EnsureSupport();
        EnsureNotClosed();
        if (AssigneeId != userId)
            throw ExceptionFactory.InvalidState("Only the assignee can do this.");
    }

    /// <summary>
    /// Reads a current participant
    /// </summary>
    /// <param name="participantId">Participant id</param>
    /// <returns>The participant</returns>
    private ConversationParticipant GetActive(Guid participantId)
        => FindActive(participantId)
            ?? throw ExceptionFactory.EntityNotFound<ConversationParticipant>(participantId);

    /// <summary>
    /// Reads a note
    /// </summary>
    /// <param name="noteId">Note id</param>
    /// <returns>The note</returns>
    private ConversationNote GetNote(Guid noteId)
        => Notes.FirstOrDefault(x => x.Id == noteId)
            ?? throw ExceptionFactory.EntityNotFound<ConversationNote>(noteId);

    /// <summary>
    /// Reads an invitation that can still be answered
    /// </summary>
    /// <param name="transferId">Transfer id</param>
    /// <param name="now">Now</param>
    /// <returns>The invitation</returns>
    private ConversationTransfer GetAnswerable(
        Guid transferId,
        DateTime now)
    {
        EnsureSupport();
        EnsureNotClosed();
        var transfer = Transfers.FirstOrDefault(x => x.Id == transferId)
            ?? throw ExceptionFactory.EntityNotFound<ConversationTransfer>(transferId);
        if (transfer.Status != TransferStatus.Pending || transfer.ExpiresAt <= now)
            throw ExceptionFactory.InvalidStatus("The invitation is no longer waiting.");

        return transfer;
    }

    /// <summary>
    /// Adds a participant, or brings a former one back
    /// </summary>
    /// <param name="participantId">Participant id</param>
    /// <param name="kind">Kind</param>
    /// <param name="role">Role</param>
    private void Join(
        Guid participantId,
        ParticipantKind kind,
        ParticipantRole role = ParticipantRole.Member)
    {
        var participant = Participants.FirstOrDefault(x => x.ParticipantId == participantId);
        if (participant is not null)
        {
            participant.Rejoin();
            return;
        }

        var joined = ConversationParticipant.Create(
            Id,
            participantId,
            kind,
            role);
        Participants.Add(joined);
    }

    /// <summary>
    /// Makes a user the owner of the conversation
    /// </summary>
    /// <param name="userId">User id</param>
    private void AssignTo(Guid userId)
    {
        AssigneeId = userId;
        LastActivityAt = DateTime.UtcNow;
        Join(userId, ParticipantKind.User);
    }

    /// <summary>
    /// Resolves an invitation and records its outcome
    /// </summary>
    /// <param name="transfer">Transfer</param>
    /// <param name="status">Status</param>
    /// <param name="outcome">Outcome</param>
    /// <param name="actorId">Actor id</param>
    /// <param name="now">Now</param>
    private void EndTransfer(
        ConversationTransfer transfer,
        TransferStatus status,
        AssignmentOutcome outcome,
        Guid? actorId,
        DateTime now)
    {
        transfer.Resolve(status, now);
        Record(
            AssignmentAction.Transfer,
            outcome,
            actorId,
            transfer.FromUserId,
            transfer.ToUserId,
            transfer.Reason);
    }

    /// <summary>
    /// Adds a line to the assignment history
    /// </summary>
    /// <param name="action">Action</param>
    /// <param name="outcome">Outcome</param>
    /// <param name="actorId">Actor id</param>
    /// <param name="previousAssigneeId">Previous assignee id</param>
    /// <param name="newAssigneeId">New assignee id</param>
    /// <param name="reason">Reason</param>
    private void Record(
        AssignmentAction action,
        AssignmentOutcome outcome,
        Guid? actorId,
        Guid? previousAssigneeId,
        Guid? newAssigneeId,
        string? reason = null)
    {
        var assignment = ConversationAssignment.Create(
            Id,
            action,
            outcome,
            actorId,
            previousAssigneeId,
            newAssigneeId,
            reason);
        Assignments.Add(assignment);
    }

    /// <summary>
    /// Closes the conversation for good
    /// </summary>
    private void Close()
    {
        Status = ConversationStatus.Closed;
        ClosedAt = DateTime.UtcNow;
        LastActivityAt = ClosedAt.Value;
    }

    #endregion
}
