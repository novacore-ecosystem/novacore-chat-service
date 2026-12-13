using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Configuration.Repositories;

public sealed class TagRepo(ChatDbContext context)
    : ChatBaseRepository<Tag>(context), ITagRepository
{
}
