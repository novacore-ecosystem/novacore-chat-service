namespace NovaCore.Chat.Application.Features.Support.Commands.SetConversationTags;

public sealed class SetConversationTagsHandler(
    IConversationReadService conversationReadService,
    ISupportSetupReadService setupReadService,
    IConversationWriteService conversationWriteService) : ICommandHandler<SetConversationTagsCommand>
{
    public async Task Handle(
        SetConversationTagsCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct);
        if (conversation?.Type != ConversationType.Support)
            throw new NotFoundException(nameof(Conversation), request.Id);

        var tags = await setupReadService.ListTagsAsync(ct);
        var unusable = request.TagIds.Any(id => !tags.Any(x => x.Id == id && x.IsActive));
        if (unusable)
            throw new BadRequestException("A label does not exist or is no longer active.");

        await conversationWriteService.SetTagsAsync(
            request.Id,
            request.TagIds,
            ct);
    }
}
