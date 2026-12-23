namespace NovaCore.Chat.Application.Features.Support.Commands.AddNote;

public sealed record AddNoteCommand(
    Guid Id,
    string Content,
    bool IsPinned,
    string? AuthorName = null) : ICommand<Guid>;
