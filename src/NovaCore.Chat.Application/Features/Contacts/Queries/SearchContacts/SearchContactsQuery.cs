namespace NovaCore.Chat.Application.Features.Contacts.Queries.SearchContacts;

public sealed record SearchContactsQuery(
    string? Text,
    int Page,
    int PageSize) : IQuery<PaginatedResult<ContactDto>>;
