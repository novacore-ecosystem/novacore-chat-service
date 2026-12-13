using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Chat.Persistence.Engine.UnitOfWork;

public sealed class ChatUnitOfWork(ChatDbContext context)
    : PostgreSqlUnitOfWork<ChatDbContext>(context), IUnitOfWork
{
}
