using NovaCore.BuildingBlock.MultiTenancy.Web.Contributors;

namespace NovaCore.Chat.API.Tenancy;

/// <summary>
/// Resolves the tenant of a platform webhook from the last segment of its url
/// </summary>
/// <remarks>
/// Platforms such as Zalo cannot send headers or tokens, so the url carries the tenant:
/// /webhooks/{platform}/{tenant}. The segment is a tenant id or key
/// </remarks>
public sealed class WebhookTenantContributor : ITenantResolveContributor
{
    private const string _prefix = "/webhooks";

    public string? Resolve(HttpContext context)
    {
        var isWebhook = context.Request.Path.StartsWithSegments(
            _prefix,
            out var rest);
        if (!isWebhook) return null;

        var segments = rest.Value?.Split(
            '/',
            StringSplitOptions.RemoveEmptyEntries);
        var hasTenant = segments is { Length: 2 };

        return hasTenant ? segments![1] : null;
    }
}
