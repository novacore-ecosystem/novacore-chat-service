using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Configuration.Repositories;

public sealed class ReasonSuggestionRepo(ChatDbContext context)
    : ChatBaseRepository<ReasonSuggestion>(context), IReasonSuggestionRepository
{
}
