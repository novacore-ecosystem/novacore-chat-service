namespace NovaCore.Chat.Application.Features.Support.Commands.AddNote;

public sealed record AddNoteCommand(
    Guid Id,
    string Content,
    bool IsPinned) : ICommand<Guid>;
