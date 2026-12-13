using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.Domain.Messages;

public sealed class MessageAttachment : BaseEntity<Guid>
{
    /// <summary>Longest file name.</summary>
    public const int MaxFileNameLength = 255;
    /// <summary>Longest content type.</summary>
    public const int MaxContentTypeLength = 150;
    /// <summary>Longest address.</summary>
    public const int MaxUrlLength = 2000;

    /// <summary>Message the file belongs to.</summary>
    public Guid MessageId { get; private set; }
    /// <summary>Kind of file.</summary>
    public AttachmentType Type { get; private set; }
    /// <summary>Name shown to people.</summary>
    public string FileName { get; private set; } = string.Empty;
    /// <summary>Media type.</summary>
    public string ContentType { get; private set; } = string.Empty;
    /// <summary>Size in bytes.</summary>
    public long Size { get; private set; }
    /// <summary>Address or storage key of the file.</summary>
    public string Url { get; private set; } = string.Empty;
    /// <summary>Width of a picture or video.</summary>
    public int? Width { get; private set; }
    /// <summary>Height of a picture or video.</summary>
    public int? Height { get; private set; }
    /// <summary>Length of a video or sound.</summary>
    public int? DurationSeconds { get; private set; }

    private MessageAttachment()
    {
    }

    /// <summary>
    /// Creates an attachment.
    /// </summary>
    /// <param name="messageId">Message id</param>
    /// <param name="attachment">Attachment</param>
    /// <returns>The attachment</returns>
    internal static MessageAttachment Create(
        Guid messageId,
        NewAttachment attachment)
    {
        if (attachment.Size < 0)
            throw ExceptionFactory.ValueTooSmall("Attachment size cannot be negative.");

        return new MessageAttachment
        {
            Id = Guid.CreateVersion7(),
            MessageId = messageId,
            Type = attachment.Type,
            FileName = Guard.Required(
                attachment.FileName,
                MaxFileNameLength,
                "File name"),
            ContentType = Guard.Required(
                attachment.ContentType,
                MaxContentTypeLength,
                "Content type"),
            Size = attachment.Size,
            Url = Guard.Required(
                attachment.Url,
                MaxUrlLength,
                "Attachment address"),
            Width = attachment.Width,
            Height = attachment.Height,
            DurationSeconds = attachment.DurationSeconds,
        };
    }
}
