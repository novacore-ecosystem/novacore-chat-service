namespace NovaCore.Chat.Application.Features.Support.Commands.AddNote;

public sealed class AddNoteHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor) : ICommandHandler<AddNoteCommand, Guid>
{
    public async Task<Guid> Handle(
        AddNoteCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct);
        if (conversation?.Type != ConversationType.Support)
            throw new NotFoundException(nameof(Conversation), request.Id);

        var authorName = string.IsNullOrWhiteSpace(request.AuthorName)
            ? actor.Name
            : request.AuthorName.Trim();

        var noteId = await conversationWriteService.AddNoteAsync(
            request.Id,
            actor.Id,
            authorName,
            request.Content,
            request.IsPinned,
            ct);

        return noteId;
    }
}
