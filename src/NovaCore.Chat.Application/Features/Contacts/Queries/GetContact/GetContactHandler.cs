namespace NovaCore.Chat.Application.Features.Contacts.Queries.GetContact;

public sealed class GetContactHandler(
    IContactReadService contactReadService) : IQueryHandler<GetContactQuery, ContactDto>
{
    public async Task<ContactDto> Handle(
        GetContactQuery request,
        CancellationToken ct = default)
    {
        var contact = await contactReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Contact), request.Id);

        return ContactDto.From(contact);
    }
}
