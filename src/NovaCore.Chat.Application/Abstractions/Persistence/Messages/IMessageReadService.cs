namespace NovaCore.Chat.Application.Abstractions.Persistence.Messages;

public interface IMessageReadService
{
    /// <summary>
    /// Reads a message with its files, mentions and reactions
    /// </summary>
    /// <param name="id">Message id</param>
    /// <returns>The message, or null</returns>
    Task<Message?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Lists messages of a conversation around a position, oldest first, without those the reader hid
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="readerId">Reader</param>
    /// <param name="beforeSequence">Only older than this</param>
    /// <param name="afterSequence">Only newer than this</param>
    /// <param name="limit">Most messages</param>
    /// <returns>A collection of messages</returns>
    Task<IReadOnlyList<Message>> ListAsync(
        Guid conversationId,
        Guid readerId,
        long? beforeSequence,
        long? afterSequence,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Lists messages written or changed after a time, across the conversations of a participant
    /// </summary>
    /// <param name="participantId">Participant</param>
    /// <param name="since">Time</param>
    /// <param name="limit">Most messages</param>
    /// <returns>A collection of messages, oldest change first</returns>
    Task<IReadOnlyList<Message>> ListChangedAsync(
        Guid participantId,
        DateTime since,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the messages that a messaging channel knows by the given ids
    /// </summary>
    /// <param name="externalMessageIds">Ids given by the channel</param>
    /// <returns>A collection of messages</returns>
    Task<IReadOnlyList<Message>> ListByExternalIdsAsync(
        IReadOnlyCollection<string> externalMessageIds,
        CancellationToken ct = default);
}
