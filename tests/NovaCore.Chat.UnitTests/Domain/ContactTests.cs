using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.UnitTests.Domain;

public class ContactTests
{
    [Fact]
    public void A_guest_becomes_a_customer_when_linked_to_an_account()
    {
        var contact = Contact.Create("Lan");
        var userId = Guid.CreateVersion7();

        contact.LinkUser(userId);

        contact.UserId.ShouldBe(userId);
        contact.IsGuest.ShouldBeFalse();
    }

    [Fact]
    public void Linking_the_same_account_twice_changes_nothing()
    {
        var userId = Guid.CreateVersion7();
        var contact = Contact.Create("Lan", userId: userId);

        contact.LinkUser(userId);

        contact.UserId.ShouldBe(userId);
    }

    [Fact]
    public void A_contact_of_one_account_cannot_move_to_another()
    {
        var contact = Contact.Create("Lan", userId: Guid.CreateVersion7());

        Should.Throw<InvalidStatusException>(
            () => contact.LinkUser(Guid.CreateVersion7()));
    }
}
