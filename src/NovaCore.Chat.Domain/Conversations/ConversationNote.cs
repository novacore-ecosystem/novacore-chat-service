namespace NovaCore.Chat.Domain.Conversations;

public sealed class ConversationNote : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest text</summary>
    public const int MaxContentLength = 4000;
    /// <summary>Longest author name</summary>
    public const int MaxAuthorNameLength = 100;

    /// <summary>Conversation the note is about</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>Who wrote it; empty for a bot or the system</summary>
    public Guid? AuthorId { get; private set; }
    /// <summary>Name shown for the author, kept as written when the account is renamed</summary>
    public string AuthorName { get; private set; } = string.Empty;
    /// <summary>Who changed it last</summary>
    public Guid? EditorId { get; private set; }
    /// <summary>Text</summary>
    public string Content { get; private set; } = string.Empty;
    /// <summary>Whether it is kept on top</summary>
    public bool IsPinned { get; private set; }

    private ConversationNote()
    {
    }

    /// <summary>
    /// Creates an internal note
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="authorId">Author id; none for a bot</param>
    /// <param name="authorName">Author name</param>
    /// <param name="content">Content</param>
    /// <param name="isPinned">Is pinned</param>
    /// <returns>The note</returns>
    internal static ConversationNote Create(
        Guid conversationId,
        Guid? authorId,
        string authorName,
        string content,
        bool isPinned)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ConversationId = conversationId,
            AuthorId = authorId,
            AuthorName = Guard.Required(
                authorName,
                MaxAuthorNameLength,
                "Author name"),
            Content = Guard.Required(
                content,
                MaxContentLength,
                "Note"),
            IsPinned = isPinned,
        };

    /// <summary>
    /// Changes the note
    /// </summary>
    /// <param name="editorId">Editor id</param>
    /// <param name="content">Content</param>
    /// <param name="isPinned">Is pinned</param>
    internal void Update(
        Guid editorId,
        string content,
        bool isPinned)
    {
        Content = Guard.Required(
            content,
            MaxContentLength,
            "Note");
        EditorId = editorId;
        IsPinned = isPinned;
    }
}
