namespace NovaCore.Chat.Persistence.Contexts.Conversations.Repositories;

public interface IConversationRepository : IRepository<Conversation, Guid>
{
    /// <summary>
    /// Loads a conversation for change, holding its row until the transaction ends.
    /// </summary>
    /// <param name="id">Conversation id</param>
    /// <param name="include">Related data to load</param>
    /// <returns>The conversation</returns>
    Task<Conversation> LockAsync(
        Guid id,
        Func<IQueryable<Conversation>, IQueryable<Conversation>>? include = null,
        CancellationToken ct = default);
}
