using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Persistence.Contexts.Channels.Repositories;

public sealed class ChannelAccountRepo(ChatDbContext context)
    : ChatBaseRepository<ChannelAccount>(context), IChannelAccountRepository
{
}
