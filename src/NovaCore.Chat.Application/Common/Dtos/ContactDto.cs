namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record ContactDto(
    Guid Id,
    string DisplayName,
    string? Email,
    string? Phone,
    Guid? UserId,
    bool IsGuest,
    DateTime CreatedAt)
{
    public static ContactDto From(Contact contact)
        => new(
            contact.Id,
            contact.DisplayName,
            contact.Email?.Value,
            contact.Phone?.Value,
            contact.UserId,
            contact.IsGuest,
            contact.CreatedAt);
}
