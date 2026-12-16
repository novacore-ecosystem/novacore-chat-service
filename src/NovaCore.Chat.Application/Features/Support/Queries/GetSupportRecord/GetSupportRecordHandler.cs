namespace NovaCore.Chat.Application.Features.Support.Queries.GetSupportRecord;

public sealed class GetSupportRecordHandler(
    IConversationReadService conversationReadService) : IQueryHandler<GetSupportRecordQuery, SupportRecordDto>
{
    public async Task<SupportRecordDto> Handle(
        GetSupportRecordQuery request,
        CancellationToken ct = default)
    {
        var conversation = await conversationReadService.FindSupportRecordAsync(
            request.Id,
            ct);
        if (conversation?.Type != ConversationType.Support)
            throw new NotFoundException(nameof(Conversation), request.Id);

        return SupportRecordDto.From(conversation);
    }
}
