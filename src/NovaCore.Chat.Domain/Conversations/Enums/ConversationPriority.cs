namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum ConversationPriority : byte
{
    /// <summary>Can wait.</summary>
    Low = 1,
    /// <summary>Default.</summary>
    Normal = 2,
    /// <summary>Ahead of normal ones.</summary>
    High = 3,
    /// <summary>First in line.</summary>
    Urgent = 4,
}
