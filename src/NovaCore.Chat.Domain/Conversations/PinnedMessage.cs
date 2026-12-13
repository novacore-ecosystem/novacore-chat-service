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
