namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record ReactionDto(
    Guid ParticipantId,
    ReactionType Type);
