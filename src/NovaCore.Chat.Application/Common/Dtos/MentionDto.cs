namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record MentionDto(
    Guid? ParticipantId,
    int Offset,
    int Length);
