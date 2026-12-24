using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Chat.Application.Abstractions.Persistence.Contacts;
using NovaCore.Chat.Application.Abstractions.Security;
using NovaCore.Chat.Application.Features.Support.Commands.LinkGuestContact;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.UnitTests.Application;

public class LinkGuestContactTests
{
    private readonly IContactReadService _reader = Substitute.For<IContactReadService>();
    private readonly IContactWriteService _writer = Substitute.For<IContactWriteService>();
    private readonly IGuestTokenReader _tokens = Substitute.For<IGuestTokenReader>();
    private readonly IChatActor _actor = Substitute.For<IChatActor>();
    private readonly Guid _userId = Guid.CreateVersion7();
    private readonly Contact _guest = Contact.Create("Lan");

    public LinkGuestContactTests()
    {
        _actor.Id.Returns(_userId);
        _actor.Kind.Returns(ParticipantKind.User);
        _tokens.ReadContactIdAsync("token", Arg.Any<CancellationToken>())
            .Returns(_guest.Id);
        _reader.FindAsync(_guest.Id, Arg.Any<CancellationToken>())
            .Returns(_guest);
    }

    private LinkGuestContactHandler Handler()
        => new(
            _reader,
            _writer,
            _tokens,
            _actor);

    [Fact]
    public async Task A_signed_in_user_links_the_guest_they_prove_to_own()
    {
        var id = await Handler().Handle(new LinkGuestContactCommand("token"));

        id.ShouldBe(_guest.Id);
        await _writer.Received(1).LinkUserAsync(
            _guest.Id,
            _userId,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_guest_cannot_link_anything()
    {
        _actor.Kind.Returns(ParticipantKind.Guest);

        await Should.ThrowAsync<ForbiddenException>(
            () => Handler().Handle(new LinkGuestContactCommand("token")));
    }

    [Fact]
    public async Task An_invalid_guest_token_is_refused()
    {
        _tokens.ReadContactIdAsync("bad", Arg.Any<CancellationToken>())
            .Returns((Guid?)null);

        await Should.ThrowAsync<BadRequestException>(
            () => Handler().Handle(new LinkGuestContactCommand("bad")));
        await _writer.DidNotReceiveWithAnyArgs().LinkUserAsync(default, default);
    }

    [Fact]
    public async Task An_account_with_another_contact_is_not_merged()
    {
        var own = Contact.Create("Lan", userId: _userId);
        _reader.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(own);

        await Should.ThrowAsync<ConflictException>(
            () => Handler().Handle(new LinkGuestContactCommand("token")));
    }
}
