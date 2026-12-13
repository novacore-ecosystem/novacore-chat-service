using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Contacts.Repositories;

public sealed class ContactRepo(ChatDbContext context)
    : ChatBaseRepository<Contact>(context), IContactRepository
{
}
