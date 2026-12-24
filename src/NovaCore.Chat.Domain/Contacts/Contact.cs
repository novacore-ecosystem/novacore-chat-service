using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Chat.Domain.Contacts;

public sealed class Contact : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest id on a messaging platform</summary>
    public const int MaxExternalIdLength = 500;

    /// <summary>Name of the customer</summary>
    public string DisplayName { get; private set; } = string.Empty;
    /// <summary>Email address</summary>
    public Email? Email { get; private set; }
    /// <summary>Phone number</summary>
    public PhoneNumber? Phone { get; private set; }
    /// <summary>Account of the customer; empty for a guest</summary>
    public Guid? UserId { get; private set; }
    /// <summary>Messaging platform the customer wrote from; empty for the web</summary>
    public ContactChannel? ExternalChannel { get; private set; }
    /// <summary>Id of the customer on that platform</summary>
    public string? ExternalId { get; private set; }
    /// <summary>Whether the customer has no account</summary>
    public bool IsGuest => UserId is null;

    private Contact()
    {
    }

    /// <summary>
    /// Creates a customer
    /// </summary>
    /// <param name="displayName">Name</param>
    /// <param name="email">Email</param>
    /// <param name="phone">Phone number</param>
    /// <param name="userId">Account</param>
    /// <returns>The contact</returns>
    public static Contact Create(
        string displayName,
        Email? email = null,
        PhoneNumber? phone = null,
        Guid? userId = null)
    {
        var contact = new Contact
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
        };
        contact.Update(
            displayName,
            email,
            phone);

        return contact;
    }

    /// <summary>
    /// Creates a customer who writes from a messaging platform
    /// </summary>
    /// <param name="channel">Messaging platform</param>
    /// <param name="externalId">Id of the customer on the platform</param>
    /// <param name="displayName">Name</param>
    /// <returns>The contact</returns>
    public static Contact CreateExternal(
        ContactChannel channel,
        string externalId,
        string displayName)
    {
        var contact = Create(displayName);
        contact.ExternalChannel = channel;
        contact.ExternalId = Guard.Required(
            externalId,
            MaxExternalIdLength,
            "External id");

        return contact;
    }

    /// <summary>
    /// Ties a guest contact to the account of the customer, keeping its history
    /// </summary>
    /// <param name="userId">Account</param>
    public void LinkUser(Guid userId)
    {
        if (UserId == userId) return;

        if (UserId is not null)
            throw new InvalidStatusException("The contact already belongs to another account.");

        UserId = userId;
    }

    /// <summary>
    /// Changes how the customer is called and reached
    /// </summary>
    /// <param name="displayName">Name</param>
    /// <param name="email">Email</param>
    /// <param name="phone">Phone number</param>
    public void Update(
        string displayName,
        Email? email,
        PhoneNumber? phone)
    {
        DisplayName = Guard.Required(
            displayName,
            MaxNameLength,
            "Name");
        Email = email;
        Phone = phone;
    }
}
