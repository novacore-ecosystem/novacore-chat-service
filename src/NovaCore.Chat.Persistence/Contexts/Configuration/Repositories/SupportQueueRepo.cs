using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Configuration.Repositories;

public sealed class SupportQueueRepo(ChatDbContext context)
    : ChatBaseRepository<SupportQueue>(context), ISupportQueueRepository
{
}
