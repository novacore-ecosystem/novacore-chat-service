using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.BuildingBlock.SharedKernel.Extensions;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Infrastructure.Tenancy;

namespace NovaCore.Chat.Infrastructure.Realtime;

/// <summary>
/// Live connection of a user or guest; joins the groups events are addressed to
/// </summary>
/// <remarks>
/// Events only: everything is changed through the REST API.
/// </remarks>
[Authorize(Policy = PolicyName)]
public sealed class ChatHub(IOptions<TenancySettings> tenancy) : Hub
{
    /// <summary>Route of the hub</summary>
    public const string Path = "/hubs/chat";
    /// <summary>Authorization policy that admits users and guests</summary>
    public const string PolicyName = "chat-participant";

    /// <summary>
    /// Joins the groups of the caller
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        if (!Guid.TryParse(Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var participantId))
        {
            Context.Abort();
            return;
        }

        var tenantId = GetTenantId();
        await JoinAsync(HubGroups.Participant(tenantId, participantId));
        if (IsStaff())
            await JoinAsync(HubGroups.Staff(tenantId));

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Adds the connection to a group
    /// </summary>
    /// <param name="group">Group</param>
    private async Task JoinAsync(string group)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            group,
            Context.ConnectionAborted);
    }

    /// <summary>
    /// Whether the caller serves or watches support
    /// </summary>
    /// <returns>True for staff</returns>
    private bool IsStaff()
    {
        var owned = Context.User!.GetPermissions()
            .ToHashSet(StringComparer.Ordinal);

        return owned.Contains(Permissions.Root)
            || owned.Contains(ChatPermissions.Support.Serve)
            || owned.Contains(ChatPermissions.Support.View);
    }

    /// <summary>
    /// Reads the tenant of the caller
    /// </summary>
    /// <returns>Tenant, or null for the host</returns>
    private Guid? GetTenantId()
    {
        if (!tenancy.Value.Enabled) return null;

        return Guid.TryParse(
            Context.User?.FindFirst(AppClaimTypes.TenantId)?.Value,
            out var id)
            ? id
            : null;
    }
}
