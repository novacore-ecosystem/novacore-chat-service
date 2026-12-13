namespace NovaCore.Chat.Application.Features.Support.Commands.CreateGuestSession;

public sealed record CreateGuestSessionCommand(
    string DisplayName,
    string? Email,
    string? Phone) : ICommand<GuestSessionDto>;
