namespace NovaCore.Chat.Application.Abstractions.Security;

public sealed record GuestToken(
    string AccessToken,
    DateTime ExpiresAt);
