namespace NovaCore.Chat.Application.Features.Contacts.Commands.UpdateContact;

public sealed record UpdateContactCommand(
    Guid Id,
    string DisplayName,
    string? Email,
    string? Phone) : ICommand;
