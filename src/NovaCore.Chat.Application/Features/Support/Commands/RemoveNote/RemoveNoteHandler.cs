namespace NovaCore.Chat.Application.Features.Support.Commands.RemoveNote;

public sealed class RemoveNoteHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService) : ICommandHandler<RemoveNoteCommand>
{
    public async Task Handle(
        RemoveNoteCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct);
        if (conversation?.Type != ConversationType.Support)
            throw new NotFoundException(nameof(Conversation), request.Id);

        await conversationWriteService.RemoveNoteAsync(
            request.Id,
            request.NoteId,
            ct);
    }
}
