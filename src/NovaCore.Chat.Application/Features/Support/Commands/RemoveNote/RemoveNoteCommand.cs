namespace NovaCore.Chat.Application.Features.Support.Commands.RemoveNote;

public sealed record RemoveNoteCommand(
    Guid Id,
    Guid NoteId) : ICommand;
