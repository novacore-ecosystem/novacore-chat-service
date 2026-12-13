namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record ReceiptDto(
    Guid ConversationId,
    Guid ParticipantId,
    long LastDeliveredSequence,
    long LastReadSequence);
