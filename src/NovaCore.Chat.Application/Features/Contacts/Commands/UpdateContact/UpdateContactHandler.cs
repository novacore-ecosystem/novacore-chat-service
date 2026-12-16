using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Application.Features.Contacts.Commands.UpdateContact;

public sealed class UpdateContactHandler(
    IContactWriteService contactWriteService) : ICommandHandler<UpdateContactCommand>
{
    public async Task Handle(
        UpdateContactCommand request,
        CancellationToken ct = default)
    {
        var email = string.IsNullOrWhiteSpace(request.Email)
            ? null
            : Email.Create(request.Email.Trim());
        var phone = string.IsNullOrWhiteSpace(request.Phone)
            ? null
            : PhoneNumber.Create(request.Phone.Trim());
        await contactWriteService.UpdateAsync(
            request.Id,
            request.DisplayName,
            email,
            phone,
            ct);
    }
}
