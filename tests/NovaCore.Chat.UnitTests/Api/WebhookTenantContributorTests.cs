using Microsoft.AspNetCore.Http;

using NovaCore.Chat.API.Tenancy;

namespace NovaCore.Chat.UnitTests.Api;

public class WebhookTenantContributorTests
{
    private readonly WebhookTenantContributor _contributor = new();

    private static HttpContext Context(string path)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = path;

        return context;
    }

    [Theory]
    [InlineData("/webhooks/zalo/acme", "acme")]
    [InlineData("/webhooks/zalo/0b6d3a52-1111-2222-3333-444455556666/", "0b6d3a52-1111-2222-3333-444455556666")]
    public void The_tenant_is_the_segment_after_the_platform(
        string path,
        string expected)
    {
        _contributor.Resolve(Context(path)).ShouldBe(expected);
    }

    [Theory]
    [InlineData("/webhooks/zalo")]
    [InlineData("/webhooks/zalo/acme/extra")]
    [InlineData("/support/conversations")]
    [InlineData("/")]
    public void Any_other_path_names_no_tenant(string path)
    {
        _contributor.Resolve(Context(path)).ShouldBeNull();
    }
}
