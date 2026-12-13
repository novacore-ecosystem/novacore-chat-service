namespace NovaCore.Chat.Domain.Conversations;

public sealed class PinnedMessage : BaseEntity
{
    /// <summary>Conversation of the pin.</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>Pinned message.</summary>
    public Guid MessageId { get; private set; }
    /// <summary>Who pinned it.</summary>
    public Guid PinnedBy { get; private set; }

    private PinnedMessage()
    {
    }

    /// <summary>
    /// Creates a pin.
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="messageId">Message id</param>
    /// <param name="pinnedBy">Pinned by</param>
    /// <returns>The pin</returns>
    internal static PinnedMessage Create(
        Guid conversationId,
        Guid messageId,
        Guid pinnedBy)
        => new()
        {
            ConversationId = conversationId,
            MessageId = messageId,
            PinnedBy = pinnedBy,
        };
}
