namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum ConversationType : byte
{
    /// <summary>Two users.</summary>
    Direct = 1,
    /// <summary>Several users with an owner.</summary>
    Group = 2,
    /// <summary>A customer or guest and the staff serving them.</summary>
    Support = 3,
}
