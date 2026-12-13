namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum AssignmentAction : byte
{
    /// <summary>Taken from the queue.</summary>
    Acceptance = 1,
    /// <summary>Invitation to take over.</summary>
    Transfer = 2,
    /// <summary>Marked done.</summary>
    Completion = 3,
}
