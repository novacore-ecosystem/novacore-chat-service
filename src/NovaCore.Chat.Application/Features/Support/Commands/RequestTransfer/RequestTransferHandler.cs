namespace NovaCore.Chat.Application.Features.Support.Commands.RequestTransfer;

public sealed class RequestTransferHandler(
    IConversationReadService conversationReadService,
    IConversationWriteService conversationWriteService,
    IChatActor actor,
    IChatNotifier notifier,
    ChatPolicy policy) : ICommandHandler<RequestTransferCommand, TransferDto>
{
    public async Task<TransferDto> Handle(
        RequestTransferCommand request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindAsync(
            request.Id,
            ct)
            ?? throw new NotFoundException(nameof(Conversation), request.Id);
        ConversationAccess.EnsureAssignee(conversation, actor);

        var transfer = await conversationWriteService.RequestTransferAsync(
            request.Id,
            actor.Id,
            request.ToUserId,
            request.Reason,
            policy.TransferLifetime,
            ct);

        var dto = TransferDto.From(transfer);
        await notifier.NotifyAsync(
            [transfer.FromUserId, transfer.ToUserId],
            ChatEvents.TransferChanged,
            dto,
            ct);

        return dto;
    }
}
