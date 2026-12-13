namespace NovaCore.Chat.Domain.Messages.Enums;

public enum ReferenceType : byte
{
    /// <summary>Answer to a message.</summary>
    Reply = 1,
    /// <summary>Copy of a message.</summary>
    Forward = 2,
}
