namespace NovaCore.Chat.Domain.Messages.Enums;

public enum MessageStatus : byte
{
    /// <summary>Visible.</summary>
    Active = 1,
    /// <summary>Taken back by the sender.</summary>
    Recalled = 2,
}
