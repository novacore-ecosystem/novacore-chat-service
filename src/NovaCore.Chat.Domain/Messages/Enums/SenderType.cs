namespace NovaCore.Chat.Domain.Messages.Enums;

public enum SenderType : byte
{
    /// <summary>Signed-in user.</summary>
    User = 1,
    /// <summary>Contact without an account.</summary>
    Guest = 2,
    /// <summary>The service itself.</summary>
    System = 3,
    /// <summary>Automated assistant.</summary>
    Agent = 4,
}
