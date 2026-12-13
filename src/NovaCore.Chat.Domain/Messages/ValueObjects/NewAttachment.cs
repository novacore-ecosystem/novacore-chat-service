using NovaCore.Chat.Domain.Messages.Enums;

namespace NovaCore.Chat.Domain.Messages.ValueObjects;

public sealed record NewAttachment(
    AttachmentType Type,
    string FileName,
    string ContentType,
    long Size,
    string Url,
    int? Width = null,
    int? Height = null,
    int? DurationSeconds = null);
