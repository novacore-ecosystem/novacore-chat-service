using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;
using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts;

public abstract class ChatBaseRepository<TEntity>(ChatDbContext context)
    : EntityGenericRepository<ChatDbContext, TEntity, Guid>(context)
    where TEntity : class, IEntity<Guid>
{
}
