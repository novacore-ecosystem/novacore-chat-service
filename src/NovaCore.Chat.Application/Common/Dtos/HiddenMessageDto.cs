namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record HiddenMessageDto(
    Guid ConversationId,
    Guid MessageId);
