using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Conversations.Repositories;

public sealed class ConversationRepo(ChatDbContext context)
    : ChatBaseRepository<Conversation>(context), IConversationRepository
{
    private readonly ChatDbContext _context = context;

    public async Task<Conversation> LockAsync(
        Guid id,
        Func<IQueryable<Conversation>, IQueryable<Conversation>>? include = null,
        CancellationToken ct = default)
    {
        await _context.Database.ExecuteSqlAsync(
            $"SELECT 1 FROM conversations WHERE id = {id} FOR UPDATE",
            ct);

        IQueryable<Conversation> query = _context.Conversations;
        if (include is not null)
            query = include(query);

        return await query.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(nameof(Conversation), id);
    }
}
