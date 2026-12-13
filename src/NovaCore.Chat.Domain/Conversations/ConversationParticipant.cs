using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.Domain.Conversations;

public sealed class ConversationParticipant : BaseEntity, IAuditable
{
    /// <summary>Conversation the person is in.</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>User id, or the contact id of a guest.</summary>
    public Guid ParticipantId { get; private set; }
    /// <summary>Whether the person is a user or a guest.</summary>
    public ParticipantKind Kind { get; private set; }
    /// <summary>Role in the conversation.</summary>
    public ParticipantRole Role { get; private set; }
    /// <summary>Whether the person is still there.</summary>
    public ParticipantStatus Status { get; private set; }
    /// <summary>When the person joined.</summary>
    public DateTime JoinedAt { get; private set; }
    /// <summary>When the person left.</summary>
    public DateTime? LeftAt { get; private set; }
    /// <summary>Newest message that reached a device of the person.</summary>
    public long LastDeliveredSequence { get; private set; }
    /// <summary>Newest message the person read.</summary>
    public long LastReadSequence { get; private set; }
    /// <summary>Which messages notify the person.</summary>
    public NotificationMode NotificationMode { get; private set; }
    /// <summary>Silent until this time.</summary>
    public DateTime? MutedUntil { get; private set; }
    /// <summary>Whether the person is in the conversation now.</summary>
    public bool IsActive => Status == ParticipantStatus.Active;

    private ConversationParticipant()
    {
    }

    /// <summary>
    /// Moves the delivery mark forward.
    /// </summary>
    /// <param name="sequence">Message number</param>
    /// <returns>True when the mark moved</returns>
    public bool MarkDelivered(long sequence)
    {
        if (sequence <= LastDeliveredSequence)
            return false;

        LastDeliveredSequence = sequence;

        return true;
    }

    /// <summary>
    /// Moves the read mark forward; what is read was also delivered.
    /// </summary>
    /// <param name="sequence">Message number</param>
    /// <returns>True when the mark moved</returns>
    public bool MarkRead(long sequence)
    {
        if (sequence <= LastReadSequence)
            return false;

        LastReadSequence = sequence;
        MarkDelivered(sequence);

        return true;
    }

    /// <summary>
    /// Chooses how the conversation notifies the person.
    /// </summary>
    /// <param name="mode">Mode</param>
    /// <param name="mutedUntil">Silent until</param>
    public void ChangeNotification(
        NotificationMode mode,
        DateTime? mutedUntil)
    {
        NotificationMode = mode;
        MutedUntil = mutedUntil;
    }

    /// <summary>
    /// Creates an active membership.
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="participantId">Participant id</param>
    /// <param name="kind">Kind</param>
    /// <param name="role">Role</param>
    /// <returns>The participant</returns>
    internal static ConversationParticipant Create(
        Guid conversationId,
        Guid participantId,
        ParticipantKind kind,
        ParticipantRole role)
        => new()
        {
            ConversationId = conversationId,
            ParticipantId = participantId,
            Kind = kind,
            Role = role,
            Status = ParticipantStatus.Active,
            JoinedAt = DateTime.UtcNow,
            NotificationMode = NotificationMode.All,
        };

    /// <summary>
    /// Brings a former participant back.
    /// </summary>
    internal void Rejoin()
    {
        if (IsActive) return;

        Status = ParticipantStatus.Active;
        Role = ParticipantRole.Member;
        JoinedAt = DateTime.UtcNow;
        LeftAt = null;
    }

    /// <summary>
    /// Changes the role.
    /// </summary>
    /// <param name="role">Role</param>
    internal void ChangeRole(ParticipantRole role) => Role = role;

    /// <summary>
    /// Ends the membership.
    /// </summary>
    /// <param name="status">Status</param>
    internal void End(ParticipantStatus status)
    {
        Status = status;
        Role = ParticipantRole.Member;
        LeftAt = DateTime.UtcNow;
    }
}
