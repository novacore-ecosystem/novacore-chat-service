using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.Domain.Conversations;

public sealed class ConversationTransfer : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest reason.</summary>
    public const int MaxReasonLength = 500;

    /// <summary>Conversation offered.</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>Assignee who offers it.</summary>
    public Guid FromUserId { get; private set; }
    /// <summary>Staff member invited.</summary>
    public Guid ToUserId { get; private set; }
    /// <summary>Where the invitation stands.</summary>
    public TransferStatus Status { get; private set; }
    /// <summary>Why it is offered.</summary>
    public string Reason { get; private set; } = string.Empty;
    /// <summary>When it was sent.</summary>
    public DateTime RequestedAt { get; private set; }
    /// <summary>When it stops being answerable.</summary>
    public DateTime ExpiresAt { get; private set; }
    /// <summary>When it was answered or ended.</summary>
    public DateTime? ResolvedAt { get; private set; }

    private ConversationTransfer()
    {
    }

    internal static ConversationTransfer Create(
        Guid conversationId,
        Guid fromUserId,
        Guid toUserId,
        string? reason,
        DateTime requestedAt,
        DateTime expiresAt)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ConversationId = conversationId,
            FromUserId = fromUserId,
            ToUserId = toUserId,
            Status = TransferStatus.Pending,
            Reason = Guard.Optional(
                reason,
                MaxReasonLength,
                "Reason"),
            RequestedAt = requestedAt,
            ExpiresAt = expiresAt,
        };

    internal void Resolve(
        TransferStatus status,
        DateTime now)
    {
        Status = status;
        ResolvedAt = now;
    }
}
