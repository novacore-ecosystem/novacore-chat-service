namespace NovaCore.Chat.Application.Features.Contacts.Queries.SearchContacts;

public sealed class SearchContactsHandler(
    IContactReadService contactReadService) : IQueryHandler<SearchContactsQuery, PaginatedResult<ContactDto>>
{
    public async Task<PaginatedResult<ContactDto>> Handle(
        SearchContactsQuery request,
        CancellationToken ct = default)
    {
        var page = await contactReadService.SearchAsync(
            request.Text,
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(ContactDto.From)
            .ToList();

        return PaginatedResult<ContactDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
