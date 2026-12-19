using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Application.Features.Support.Commands.CreateGuestSession;

public sealed class CreateGuestSessionHandler(
    IContactWriteService contactWriteService,
    IGuestTokenIssuer tokenIssuer) : ICommandHandler<CreateGuestSessionCommand, GuestSessionDto>
{
    public async Task<GuestSessionDto> Handle(
        CreateGuestSessionCommand request,
        CancellationToken ct = default)
    {
        var email = string.IsNullOrWhiteSpace(request.Email)
            ? null
            : Email.Create(request.Email.Trim());
        var phone = string.IsNullOrWhiteSpace(request.Phone)
            ? null
            : PhoneNumber.Create(request.Phone.Trim());
        var contact = Contact.Create(
            request.DisplayName,
            email,
            phone);
        await contactWriteService.AddAsync(contact, ct);

        var token = tokenIssuer.Issue(contact.Id, contact.DisplayName);

        return new GuestSessionDto(
            contact.Id,
            token.AccessToken,
            token.ExpiresAt);
    }
}
