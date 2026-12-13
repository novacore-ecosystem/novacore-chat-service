namespace NovaCore.Chat.Domain.Conversations;

public sealed class ConversationRating : BaseEntity, IAuditable
{
    /// <summary>Longest comment.</summary>
    public const int MaxCommentLength = 2000;

    /// <summary>Rated conversation.</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>Stars from one to five.</summary>
    public byte Stars { get; private set; }
    /// <summary>What the customer said.</summary>
    public string Comment { get; private set; } = string.Empty;

    private ConversationRating()
    {
    }

    /// <summary>
    /// Creates a rating.
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="stars">Stars</param>
    /// <param name="comment">Comment</param>
    /// <returns>The rating</returns>
    internal static ConversationRating Create(
        Guid conversationId,
        byte stars,
        string? comment)
    {
        if (stars is < 1 or > 5)
            throw ExceptionFactory.InvalidRange("Stars must be between 1 and 5.");

        return new ConversationRating
        {
            ConversationId = conversationId,
            Stars = stars,
            Comment = Guard.Optional(
                comment,
                MaxCommentLength,
                "Comment"),
        };
    }
}
