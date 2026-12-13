using NovaCore.Chat.Domain.Messages.Enums;

namespace NovaCore.Chat.Domain.Messages.ValueObjects;

public sealed record MessageDraft(
    string ClientMessageId,
    MessageType Type,
    string Content,
    MessageFormat Format = MessageFormat.PlainText,
    ReferenceType? ReferenceType = null,
    Guid? ReferenceMessageId = null,
    IReadOnlyList<NewAttachment>? Attachments = null,
    IReadOnlyList<NewMention>? Mentions = null);
