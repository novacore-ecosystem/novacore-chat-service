namespace NovaCore.Chat.Domain.Messages.Enums;

public enum MessageType : byte
{
    /// <summary>Written text.</summary>
    Text = 1,
    /// <summary>Pictures.</summary>
    Image = 2,
    /// <summary>Files.</summary>
    File = 3,
    /// <summary>Notice of something that happened.</summary>
    System = 4,
}
