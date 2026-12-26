using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record GuestSessionDto(
    Guid ContactId,
    [Sensitive(visibleTail: 4)] string AccessToken,
    DateTime ExpiresAt);
