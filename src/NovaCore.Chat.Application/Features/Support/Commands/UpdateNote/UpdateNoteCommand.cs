namespace NovaCore.Chat.Application.Features.Support.Commands.UpdateNote;

public sealed record UpdateNoteCommand(
    Guid Id,
    Guid NoteId,
    string Content,
    bool IsPinned) : ICommand;
