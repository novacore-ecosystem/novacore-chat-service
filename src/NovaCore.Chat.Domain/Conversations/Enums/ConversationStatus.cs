namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum ConversationStatus : byte
{
    /// <summary>Waiting for staff to accept it.</summary>
    Queued = 1,
    /// <summary>Active.</summary>
    Open = 2,
    /// <summary>Finished for good.</summary>
    Closed = 3,
}
