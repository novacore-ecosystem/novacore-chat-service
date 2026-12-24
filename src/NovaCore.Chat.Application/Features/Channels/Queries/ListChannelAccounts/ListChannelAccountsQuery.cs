namespace NovaCore.Chat.Application.Features.Channels.Queries.ListChannelAccounts;

public sealed record ListChannelAccountsQuery : IQuery<IReadOnlyList<ChannelAccountDto>>;
