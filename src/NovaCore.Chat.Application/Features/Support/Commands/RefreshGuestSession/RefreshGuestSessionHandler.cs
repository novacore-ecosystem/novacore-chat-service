namespace NovaCore.Chat.Application.Features.Support.Commands.RefreshGuestSession;

public sealed class RefreshGuestSessionHandler(
    IContactReadService contactReadService,
    IChatActor actor,
    IGuestTokenIssuer tokenIssuer) : ICommandHandler<RefreshGuestSessionCommand, GuestSessionDto>
{
    public async Task<GuestSessionDto> Handle(
        RefreshGuestSessionCommand request,
        CancellationToken ct = default)
    {
        if (actor.Kind != ParticipantKind.Guest)
            throw new ForbiddenException("Only guests renew guest sessions.");

        var contact = await contactReadService.FindAsync(actor.Id, ct)
            ?? throw new NotFoundException(nameof(Contact), actor.Id);
        var token = tokenIssuer.Issue(contact.Id, contact.DisplayName);

        return new GuestSessionDto(
            contact.Id,
            token.AccessToken,
            token.ExpiresAt);
    }
}
