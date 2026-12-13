namespace NovaCore.Chat.Domain.Conversations.Enums;

public enum ParticipantKind : byte
{
    /// <summary>Signed-in user.</summary>
    User = 1,
    /// <summary>Contact without an account.</summary>
    Guest = 2,
}
