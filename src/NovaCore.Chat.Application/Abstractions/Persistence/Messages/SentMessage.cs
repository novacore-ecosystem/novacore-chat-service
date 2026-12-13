namespace NovaCore.Chat.Application.Abstractions.Persistence.Messages;

public sealed record SentMessage(
    Message Message,
    Conversation Conversation,
    bool IsNew);
