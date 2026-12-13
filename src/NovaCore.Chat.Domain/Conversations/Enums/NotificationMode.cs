namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum NotificationMode : byte
{
    /// <summary>Every message.</summary>
    All = 1,
    /// <summary>Only messages that mention the participant.</summary>
    Mentions = 2,
    /// <summary>Nothing.</summary>
    None = 3,
}
