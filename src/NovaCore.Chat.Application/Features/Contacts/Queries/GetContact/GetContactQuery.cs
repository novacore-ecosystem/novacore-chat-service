namespace NovaCore.Chat.Application.Features.Contacts.Queries.GetContact;

public sealed record GetContactQuery(Guid Id) : IQuery<ContactDto>;
