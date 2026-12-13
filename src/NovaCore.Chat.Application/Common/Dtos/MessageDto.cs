namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record MessageDto(
    Guid Id,
    Guid ConversationId,
    long Sequence,
    Guid? SenderId,
    SenderType SenderType,
    Guid? ActorId,
    string ClientMessageId,
    MessageType Type,
    string Content,
    MessageFormat Format,
    MessageStatus Status,
    DateTime CreatedAt,
    DateTime? RecalledAt,
    ReferenceType? ReferenceType,
    Guid? ReferenceMessageId,
    IReadOnlyList<AttachmentDto> Attachments,
    IReadOnlyList<MentionDto> Mentions,
    IReadOnlyList<ReactionDto> Reactions)
{
    public static MessageDto From(Message message)
    {
        // A recalled message keeps its content in storage but shows none of it
        var isRecalled = message.Status == MessageStatus.Recalled;
        var attachments = message.Attachments
            .Where(_ => !isRecalled)
            .Select(AttachmentDto.From)
            .ToList();
        var mentions = message.Mentions
            .Where(_ => !isRecalled)
            .Select(x => new MentionDto(
                x.ParticipantId,
                x.Offset,
                x.Length))
            .ToList();
        var reactions = message.Reactions
            .Where(_ => !isRecalled)
            .Select(x => new ReactionDto(x.ParticipantId, x.Type))
            .ToList();

        return new MessageDto(
            message.Id,
            message.ConversationId,
            message.Sequence,
            message.SenderId,
            message.SenderType,
            message.ActorId,
            message.ClientMessageId,
            message.Type,
            isRecalled ? string.Empty : message.Content,
            message.Format,
            message.Status,
            message.CreatedAt,
            message.RecalledAt,
            message.ReferenceType,
            message.ReferenceMessageId,
            attachments,
            mentions,
            reactions);
    }
}
