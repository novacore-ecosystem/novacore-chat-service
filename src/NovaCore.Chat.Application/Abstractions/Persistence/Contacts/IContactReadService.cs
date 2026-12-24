namespace NovaCore.Chat.Application.Abstractions.Persistence.Contacts;

public interface IContactReadService
{
    /// <summary>
    /// Reads a contact
    /// </summary>
    /// <param name="id">Contact id</param>
    /// <returns>The contact, or null</returns>
    Task<Contact?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the contact of an account
    /// </summary>
    /// <param name="userId">User id</param>
    /// <returns>The contact, or null</returns>
    Task<Contact?> FindByUserIdAsync(
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads a customer of a messaging platform
    /// </summary>
    /// <param name="channel">Messaging platform</param>
    /// <param name="externalId">Id on the platform</param>
    /// <returns>The contact, or null</returns>
    Task<Contact?> FindByExternalAsync(
        ContactChannel channel,
        string externalId,
        CancellationToken ct = default);

    /// <summary>
    /// Searches contacts by name, email or phone
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="page">Page number from one</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of contacts</returns>
    Task<PaginatedResult<Contact>> SearchAsync(
        string? text,
        int page,
        int pageSize,
        CancellationToken ct = default);
}
