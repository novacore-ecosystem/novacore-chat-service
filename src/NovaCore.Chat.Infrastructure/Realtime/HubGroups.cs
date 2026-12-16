namespace NovaCore.Chat.Infrastructure.Realtime;

internal static class HubGroups
{
    /// <summary>
    /// Group of one person inside a tenant
    /// </summary>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <param name="participantId">Person</param>
    /// <returns>Group name</returns>
    internal static string Participant(
        Guid? tenantId,
        Guid participantId)
        => $"{Prefix(tenantId)}:participant:{participantId}";

    /// <summary>
    /// Group of the support staff of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <returns>Group name</returns>
    internal static string Staff(Guid? tenantId) => $"{Prefix(tenantId)}:staff";

    /// <summary>
    /// Start of a group name of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The prefix</returns>
    private static string Prefix(
        Guid? tenantId) => tenantId?.ToString() ?? "host";
}
