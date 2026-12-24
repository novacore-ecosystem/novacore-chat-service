using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Chat.Application.Abstractions.Persistence.Contacts;

namespace NovaCore.Chat.Persistence.Contexts.Contacts.Read;

public sealed class ContactReadService(ChatDbContext context)
    : IContactReadService, IPersistenceService
{
    public async Task<Contact?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Contacts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Contact?> FindByUserIdAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        return await context.Contacts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, ct);
    }

    public async Task<Contact?> FindByExternalAsync(
        ContactChannel channel,
        string externalId,
        CancellationToken ct = default)
    {
        return await context.Contacts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ExternalChannel == channel
                    && x.ExternalId == externalId,
                ct);
    }

    public async Task<PaginatedResult<Contact>> SearchAsync(
        string? text,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = context.Contacts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(text))
        {
            // Email and phone are converted values, which the database can only match exactly
            var pattern = LikePattern.Contains(text);
            var exact = text.Trim();
            var email = Email.IsValid(exact)
                ? Email.Create(exact)
                : null;
            var phone = PhoneNumber.IsValid(exact)
                ? PhoneNumber.Create(exact)
                : null;
            query = query.Where(x => EF.Functions.ILike(x.DisplayName, pattern)
                || (email != null && x.Email == email)
                || (phone != null && x.Phone == phone));
        }

        return await query
            .OrderBy(x => x.DisplayName)
            .ThenBy(x => x.Id)
            .ToPageAsync(
                page,
                pageSize,
                ct);
    }
}
