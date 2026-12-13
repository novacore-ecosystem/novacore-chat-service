namespace NovaCore.Chat.Domain.Conversations;

public sealed class ConversationTag : BaseEntity
{
    /// <summary>Labelled conversation.</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>Label.</summary>
    public Guid TagId { get; private set; }

    private ConversationTag()
    {
    }

    /// <summary>
    /// Puts a label on a conversation.
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="tagId">Tag id</param>
    /// <returns>The link</returns>
    internal static ConversationTag Create(
        Guid conversationId,
        Guid tagId)
        => new()
        {
            ConversationId = conversationId,
            TagId = tagId,
        };
}
