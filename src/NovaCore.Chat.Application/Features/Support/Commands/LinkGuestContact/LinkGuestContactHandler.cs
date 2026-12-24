namespace NovaCore.Chat.Application.Features.Support.Commands.LinkGuestContact;

public sealed class LinkGuestContactHandler(
    IContactReadService contactReadService,
    IContactWriteService contactWriteService,
    IGuestTokenReader guestTokenReader,
    IChatActor actor) : ICommandHandler<LinkGuestContactCommand, Guid>
{
    public async Task<Guid> Handle(
        LinkGuestContactCommand request,
        CancellationToken ct = default)
    {
        if (actor.Kind != ParticipantKind.User)
            throw new ForbiddenException("Only a signed-in user can link a guest.");

        var contactId = await guestTokenReader.ReadContactIdAsync(request.GuestToken, ct)
            ?? throw new BadRequestException("The guest token is not valid.");
        var contact = await contactReadService.FindAsync(contactId, ct)
            ?? throw new NotFoundException(nameof(Contact), contactId);

        var own = await contactReadService.FindByUserIdAsync(actor.Id, ct);
        var hasOtherContact = own is not null && own.Id != contact.Id;
        if (hasOtherContact)
            throw new ConflictException("The account already has a contact, history cannot be merged yet.");

        await contactWriteService.LinkUserAsync(
            contact.Id,
            actor.Id,
            ct);

        return contact.Id;
    }
}
