using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Messages.Repositories;

public sealed class MessageRepo(ChatDbContext context)
    : ChatBaseRepository<Message>(context), IMessageRepository
{
}
