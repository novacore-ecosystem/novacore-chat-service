using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.Domain.Conversations;

public sealed class ConversationAssignment : BaseEntity<Guid>
{
    /// <summary>Conversation concerned.</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>What was done.</summary>
    public AssignmentAction Action { get; private set; }
    /// <summary>How it ended.</summary>
    public AssignmentOutcome Outcome { get; private set; }
    /// <summary>Who did it; empty when the system did.</summary>
    public Guid? ActorId { get; private set; }
    /// <summary>Assignee before.</summary>
    public Guid? PreviousAssigneeId { get; private set; }
    /// <summary>Assignee after, or the invited user.</summary>
    public Guid? NewAssigneeId { get; private set; }
    /// <summary>Why.</summary>
    public string Reason { get; private set; } = string.Empty;
    /// <summary>When it happened.</summary>
    public DateTime OccurredAt { get; private set; }

    private ConversationAssignment()
    {
    }

    internal static ConversationAssignment Create(
        Guid conversationId,
        AssignmentAction action,
        AssignmentOutcome outcome,
        Guid? actorId,
        Guid? previousAssigneeId,
        Guid? newAssigneeId,
        string? reason)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ConversationId = conversationId,
            Action = action,
            Outcome = outcome,
            ActorId = actorId,
            PreviousAssigneeId = previousAssigneeId,
            NewAssigneeId = newAssigneeId,
            Reason = reason ?? string.Empty,
            OccurredAt = DateTime.UtcNow,
        };
}
