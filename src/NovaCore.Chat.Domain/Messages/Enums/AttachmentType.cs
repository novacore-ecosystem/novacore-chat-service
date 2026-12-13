namespace NovaCore.Chat.Domain.Messages.Enums;

public enum AttachmentType : byte
{
    /// <summary>Picture.</summary>
    Image = 1,
    /// <summary>Any file.</summary>
    File = 2,
    /// <summary>Video.</summary>
    Video = 3,
    /// <summary>Sound.</summary>
    Audio = 4,
}
