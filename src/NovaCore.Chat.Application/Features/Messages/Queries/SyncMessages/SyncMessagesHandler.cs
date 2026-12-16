namespace NovaCore.Chat.Application.Features.Messages.Queries.SyncMessages;

public sealed class SyncMessagesHandler(
    IMessageReadService messageReadService,
    IChatActor actor) : IQueryHandler<SyncMessagesQuery, SyncDto>
{
    public async Task<SyncDto> Handle(
        SyncMessagesQuery request,
        CancellationToken ct = default)
    {
        var since = request.Since.ToUniversalTime();
        var messages = await messageReadService.ListChangedAsync(
            actor.Id,
            since,
            request.Limit,
            ct);
        var items = messages
            .Select(MessageDto.From)
            .ToList();
        var nextSince = messages.Count == 0
            ? since
            : messages[^1].UpdatedAt;

        return new SyncDto(items, nextSince);
    }
}
