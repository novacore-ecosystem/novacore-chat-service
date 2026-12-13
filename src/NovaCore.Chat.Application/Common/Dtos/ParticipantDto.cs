namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record ParticipantDto(
    Guid ParticipantId,
    ParticipantKind Kind,
    ParticipantRole Role,
    ParticipantStatus Status,
    DateTime JoinedAt,
    long LastDeliveredSequence,
    long LastReadSequence)
{
    public static ParticipantDto From(ConversationParticipant participant)
        => new(
            participant.ParticipantId,
            participant.Kind,
            participant.Role,
            participant.Status,
            participant.JoinedAt,
            participant.LastDeliveredSequence,
            participant.LastReadSequence);
}
