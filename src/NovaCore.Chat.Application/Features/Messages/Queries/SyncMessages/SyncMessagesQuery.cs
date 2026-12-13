namespace NovaCore.Chat.Application.Features.Messages.Queries.SyncMessages;

public sealed record SyncMessagesQuery(
    DateTime Since,
    int Limit) : IQuery<SyncDto>;
