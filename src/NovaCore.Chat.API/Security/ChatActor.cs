using System.Security.Claims;

using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Chat.Application.Abstractions.Security;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.API.Security;

/// <summary>
/// Tells the use cases who is calling, a signed-in user or a guest
/// </summary>
public sealed class ChatActor(
    IHttpContextAccessor httpContextAccessor) : IChatActor
{
    public Guid Id => Guid.TryParse(
        User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
        out var id)
        ? id
        : throw new UnauthorizedException("The token names no caller.");

    public ParticipantKind Kind => User?.HasClaim(x => x.Type == AuthSchemes.GuestClaim) == true
        ? ParticipantKind.Guest
        : ParticipantKind.User;

    public string Name => User?.FindFirst(ClaimTypes.Name)?.Value
        ?? User?.FindFirst("name")?.Value
        ?? "Staff";

    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public bool Has(
        string permission) => User?.HasAnyPermission(permission) == true;
}
