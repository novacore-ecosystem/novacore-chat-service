namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum TransferStatus : byte
{
    /// <summary>Waiting for the invited user.</summary>
    Pending = 1,
    /// <summary>Ownership moved.</summary>
    Accepted = 2,
    /// <summary>The invited user said no.</summary>
    Rejected = 3,
    /// <summary>Withdrawn by the sender.</summary>
    Cancelled = 4,
    /// <summary>Not answered in time.</summary>
    Expired = 5,
}
