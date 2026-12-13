namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum ParticipantRole : byte
{
    /// <summary>Leads a group.</summary>
    Owner = 1,
    /// <summary>Helps the owner run a group.</summary>
    Deputy = 2,
    /// <summary>Takes part.</summary>
    Member = 3,
}
