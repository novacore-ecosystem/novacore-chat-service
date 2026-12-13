namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum ParticipantStatus : byte
{
    /// <summary>In the conversation.</summary>
    Active = 1,
    /// <summary>Left on their own.</summary>
    Left = 2,
    /// <summary>Taken out by someone else.</summary>
    Removed = 3,
}
