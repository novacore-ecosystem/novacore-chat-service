namespace NovaCore.Chat.Application.Abstractions.Persistence.Messages;

public interface IMessageWriteService
{
    /// <summary>
    /// Saves a message at the next position; a repeated client id returns the first one
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="senderId">Sender</param>
    /// <param name="senderType">Kind of sender</param>
    /// <param name="draft">What is sent</param>
    /// <returns>The message and its conversation</returns>
    Task<SentMessage> SendAsync(
        Guid conversationId,
        Guid senderId,
        SenderType senderType,
        MessageDraft draft,
        CancellationToken ct = default);

    /// <summary>
    /// Saves a notice of the service at the next position
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="actorId">Who caused it</param>
    /// <param name="content">Notice</param>
    /// <returns>The message and its conversation</returns>
    Task<SentMessage> AddNoticeAsync(
        Guid conversationId,
        Guid? actorId,
        string content,
        CancellationToken ct = default);

    /// <summary>
    /// Takes a message back
    /// </summary>
    /// <param name="id">Message id</param>
    /// <param name="senderId">Who asks</param>
    /// <param name="window">How long after sending it is allowed</param>
    Task RecallAsync(
        Guid id,
        Guid senderId,
        TimeSpan window,
        CancellationToken ct = default);

    /// <summary>
    /// Sets the reaction of a person
    /// </summary>
    /// <param name="id">Message id</param>
    /// <param name="participantId">Person</param>
    /// <param name="type">Reaction</param>
    Task ReactAsync(
        Guid id,
        Guid participantId,
        ReactionType type,
        CancellationToken ct = default);

    /// <summary>
    /// Removes the reaction of a person
    /// </summary>
    /// <param name="id">Message id</param>
    /// <param name="participantId">Person</param>
    Task RemoveReactionAsync(
        Guid id,
        Guid participantId,
        CancellationToken ct = default);

    /// <summary>
    /// Hides a message from one person
    /// </summary>
    /// <param name="id">Message id</param>
    /// <param name="participantId">Person</param>
    Task HideAsync(
        Guid id,
        Guid participantId,
        CancellationToken ct = default);

    /// <summary>
    /// Records the id a messaging channel gave a delivered message
    /// </summary>
    /// <param name="id">Message id</param>
    /// <param name="externalMessageId">Id on the channel</param>
    Task LinkExternalMessageAsync(
        Guid id,
        string externalMessageId,
        CancellationToken ct = default);
}
