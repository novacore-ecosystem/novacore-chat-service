namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record NoteDto(
    Guid Id,
    Guid? AuthorId,
    string AuthorName,
    Guid? EditorId,
    string Content,
    bool IsPinned,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static NoteDto From(ConversationNote note)
        => new(
            note.Id,
            note.AuthorId,
            note.AuthorName,
            note.EditorId,
            note.Content,
            note.IsPinned,
            note.CreatedAt,
            note.UpdatedAt);
}
