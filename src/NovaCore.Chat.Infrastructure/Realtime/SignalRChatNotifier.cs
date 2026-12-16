using Microsoft.AspNetCore.SignalR;

using NovaCore.Chat.Application.Abstractions.Realtime;
using NovaCore.Chat.Application.Abstractions.Tenancy;

namespace NovaCore.Chat.Infrastructure.Realtime;

/// <summary>
/// Pushes events through SignalR; a failed push never fails the request that caused it
/// </summary>
public sealed class SignalRChatNotifier(
    IHubContext<ChatHub> hubContext,
    ITenantContext tenantContext,
    IAppLogger<SignalRChatNotifier> logger) : IChatNotifier
{
    public async Task NotifyAsync(
        IReadOnlyCollection<Guid> participantIds,
        string eventName,
        object payload,
        CancellationToken ct = default)
    {
        var groups = participantIds
            .Distinct()
            .Select(x => HubGroups.Participant(tenantContext.TenantId, x))
            .ToList();
        if (groups.Count == 0) return;

        await SendAsync(
            groups,
            eventName,
            payload,
            ct);
    }

    public async Task NotifyStaffAsync(
        string eventName,
        object payload,
        CancellationToken ct = default)
    {
        await SendAsync(
            [HubGroups.Staff(tenantContext.TenantId)],
            eventName,
            payload,
            ct);
    }

    /// <summary>
    /// Sends to groups; clients catch up through sync when a push is lost
    /// </summary>
    /// <param name="groups">Groups</param>
    /// <param name="eventName">Event</param>
    /// <param name="payload">Data</param>
    private async Task SendAsync(
        IReadOnlyList<string> groups,
        string eventName,
        object payload,
        CancellationToken ct)
    {
        try
        {
            await hubContext.Clients
                .Groups(groups)
                .SendAsync(
                    eventName,
                    payload,
                    ct);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            logger.Error(
                error,
                "Push of {EventName} failed",
                eventName);
        }
    }
}
