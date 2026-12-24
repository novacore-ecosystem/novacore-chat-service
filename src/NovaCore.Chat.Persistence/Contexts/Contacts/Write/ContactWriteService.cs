using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Chat.Application.Abstractions.Persistence.Contacts;
using NovaCore.Chat.Persistence.Contexts.Contacts.Repositories;

namespace NovaCore.Chat.Persistence.Contexts.Contacts.Write;

public sealed class ContactWriteService(
    IContactRepository repository,
    IUnitOfWork unitOfWork) : IContactWriteService, IPersistenceService
{
    public async Task AddAsync(
        Contact contact,
        CancellationToken ct = default)
    {
        await repository.AddAsync(contact, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(
        Guid id,
        string displayName,
        Email? email,
        PhoneNumber? phone,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            contact => contact.Update(
                displayName,
                email,
                phone),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task LinkUserAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            contact => contact.LinkUser(userId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
