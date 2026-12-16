namespace NovaCore.Chat.Application.Features.Support.Commands.UpdateNote;

public sealed class UpdateNoteHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor) : ICommandHandler<UpdateNoteCommand>
{
    public async Task Handle(
        UpdateNoteCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct);
        if (conversation?.Type != ConversationType.Support)
            throw new NotFoundException(nameof(Conversation), request.Id);

        await conversationWriteService.UpdateNoteAsync(
            request.Id,
            request.NoteId,
            actor.Id,
            request.Content,
            request.IsPinned,
            ct);
    }
}
