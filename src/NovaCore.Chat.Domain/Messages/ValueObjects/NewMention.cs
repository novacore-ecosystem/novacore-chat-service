namespace NovaCore.Chat.Domain.Messages.ValueObjects;

public sealed record NewMention(
    Guid? ParticipantId,
    int Offset,
    int Length);
