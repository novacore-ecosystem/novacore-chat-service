namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record AttachmentDto(
    Guid Id,
    AttachmentType Type,
    string FileName,
    string ContentType,
    long Size,
    string Url,
    int? Width,
    int? Height,
    int? DurationSeconds)
{
    public static AttachmentDto From(MessageAttachment attachment)
        => new(
            attachment.Id,
            attachment.Type,
            attachment.FileName,
            attachment.ContentType,
            attachment.Size,
            attachment.Url,
            attachment.Width,
            attachment.Height,
            attachment.DurationSeconds);
}
