namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record ConversationDto(
    Guid Id,
    ConversationType Type,
    ConversationStatus Status,
    string Title,
    string Description,
    string AvatarUrl,
    Guid? ContactId,
    Guid? QueueId,
    Guid? AssigneeId,
    ConversationPriority Priority,
    string Reason,
    long LastMessageSequence,
    DateTime LastActivityAt,
    DateTime CreatedAt,
    DateTime? ClosedAt,
    IReadOnlyList<ParticipantDto> Participants,
    IReadOnlyList<Guid> PinnedMessageIds,
    byte? Stars)
{
    public static ConversationDto From(Conversation conversation)
    {
        var participants = conversation.Participants
            .Where(x => x.IsActive)
            .Select(ParticipantDto.From)
            .ToList();
        var pins = conversation.Pins
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => x.MessageId)
            .ToList();

        return new ConversationDto(
            conversation.Id,
            conversation.Type,
            conversation.Status,
            conversation.Title,
            conversation.Description,
            conversation.AvatarUrl,
            conversation.ContactId,
            conversation.QueueId,
            conversation.AssigneeId,
            conversation.Priority,
            conversation.Reason,
            conversation.LastMessageSequence,
            conversation.LastActivityAt,
            conversation.CreatedAt,
            conversation.ClosedAt,
            participants,
            pins,
            conversation.Rating?.Stars);
    }
}
