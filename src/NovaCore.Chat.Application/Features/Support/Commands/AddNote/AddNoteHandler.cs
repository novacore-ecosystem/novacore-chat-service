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

        var noteId = await conversationWriteService.AddNoteAsync(
            request.Id,
            actor.Id,
            request.Content,
            request.IsPinned,
            ct);

        return noteId;
    }
}
