namespace NovaCore.Chat.Application.Features.Support.Commands.LinkGuestContact;

public sealed record LinkGuestContactCommand(string GuestToken) : ICommand<Guid>;
