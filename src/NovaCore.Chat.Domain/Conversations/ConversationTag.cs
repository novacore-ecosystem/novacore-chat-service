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

    internal static ConversationTag Create(
        Guid conversationId,
        Guid tagId)
        => new()
        {
            ConversationId = conversationId,
            TagId = tagId,
        };
}
