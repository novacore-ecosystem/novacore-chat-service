namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record GuestSessionDto(
    Guid ContactId,
    string AccessToken,
    DateTime ExpiresAt);
