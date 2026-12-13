namespace NovaCore.Chat.Application.Features.Messages.Queries.ListMessages;

public sealed record ListMessagesQuery(
    Guid ConversationId,
    long? BeforeSequence,
    long? AfterSequence,
    int Limit) : IQuery<IReadOnlyList<MessageDto>>;
