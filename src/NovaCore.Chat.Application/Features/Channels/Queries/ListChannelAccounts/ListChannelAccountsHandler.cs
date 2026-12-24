using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Queries.ListChannelAccounts;

public sealed class ListChannelAccountsHandler(
    IChannelAccountReadService readService)
    : IQueryHandler<ListChannelAccountsQuery, IReadOnlyList<ChannelAccountDto>>
{
    public async Task<IReadOnlyList<ChannelAccountDto>> Handle(
        ListChannelAccountsQuery request,
        CancellationToken ct = default)
    {
        var accounts = await readService.ListAsync(ct);

        return accounts
            .Select(ChannelAccountDto.From)
            .ToArray();
    }
}
