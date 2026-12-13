namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum AssignmentOutcome : byte
{
    /// <summary>The assignee changed.</summary>
    Accepted = 1,
    /// <summary>The invited user said no.</summary>
    Rejected = 2,
    /// <summary>The invitation was withdrawn.</summary>
    Cancelled = 3,
    /// <summary>The invitation ran out of time.</summary>
    Expired = 4,
    /// <summary>The conversation was finished.</summary>
    Completed = 5,
}
