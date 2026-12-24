using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Application.Abstractions.Persistence.Contacts;

public interface IContactWriteService
{
    /// <summary>
    /// Saves a new contact
    /// </summary>
    /// <param name="contact">Contact</param>
    Task AddAsync(
        Contact contact,
        CancellationToken ct = default);

    /// <summary>
    /// Changes how a contact is called and reached
    /// </summary>
    /// <param name="id">Contact id</param>
    /// <param name="displayName">Name</param>
    /// <param name="email">Email</param>
    /// <param name="phone">Phone number</param>
    Task UpdateAsync(
        Guid id,
        string displayName,
        Email? email,
        PhoneNumber? phone,
        CancellationToken ct = default);

    /// <summary>
    /// Ties a guest contact to an account
    /// </summary>
    /// <param name="id">Contact id</param>
    /// <param name="userId">User id</param>
    Task LinkUserAsync(
        Guid id,
        Guid userId,
        CancellationToken ct = default);
}
