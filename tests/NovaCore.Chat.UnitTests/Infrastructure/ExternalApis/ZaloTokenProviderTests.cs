using NovaCore.BuildingBlock.Caching;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Tokens;
using NovaCore.Chat.UnitTests.Support;

namespace NovaCore.Chat.UnitTests.Infrastructure.ExternalApis;

public class ZaloTokenProviderTests
{
    private const string _renewed = """{"access_token":"new-access","refresh_token":"new-refresh","expires_in":"90000"}""";

    [Fact]
    public async Task A_token_far_from_expiry_is_used_without_calling_zalo()
    {
        var oauth = new FakeHttpHandler(_renewed);
        var kit = new ZaloTestKit(new FakeHttpHandler("{}"), oauth);

        var token = await kit.Tokens.GetAccessTokenAsync(kit.Account);

        token.ShouldBe(ZaloTestKit.AccessToken);
        oauth.Calls.ShouldBeEmpty();
    }

    [Fact]
    public async Task A_token_about_to_expire_is_renewed_and_saved_protected()
    {
        var oauth = new FakeHttpHandler(_renewed);
        var kit = new ZaloTestKit(
            new FakeHttpHandler("{}"),
            oauth,
            ZaloTestKit.Now.AddMinutes(10));

        var token = await kit.Tokens.GetAccessTokenAsync(kit.Account);

        token.ShouldBe("new-access");
        var call = oauth.Calls.ShouldHaveSingleItem();
        call.Request.Headers.GetValues("secret_key").ShouldBe(["secret"]);
        call.Body.ShouldContain("refresh_token=" + ZaloTestKit.RefreshToken);
        call.Body.ShouldContain("grant_type=refresh_token");
        await kit.Writer.Received(1).SetTokensAsync(
            kit.Account.Id,
            Arg.Is<string>(x => TestSecrets.Protector.Unprotect(x ?? string.Empty) == "new-access"),
            Arg.Is<string?>(x => TestSecrets.Protector.Unprotect(x!) == "new-refresh"),
            ZaloTestKit.Now.AddSeconds(90000),
            ZaloTestKit.Now,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_refused_renewal_marks_the_account_as_needing_authorization()
    {
        var kit = new ZaloTestKit(
            new FakeHttpHandler("{}"),
            new FakeHttpHandler("""{"error":-118,"error_name":"invalid_grant","error_reason":"refresh token expired"}"""),
            ZaloTestKit.Now.AddMinutes(10));

        var act = () => kit.Tokens.GetAccessTokenAsync(kit.Account);

        await Should.ThrowAsync<ZaloApiException>(act);
        await kit.Writer.Received(1).RequireReauthorizationAsync(kit.Account.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task An_account_that_needs_authorization_is_not_called()
    {
        var oauth = new FakeHttpHandler(_renewed);
        var kit = new ZaloTestKit(new FakeHttpHandler("{}"), oauth);
        kit.Account.RequireReauthorization();

        var act = () => kit.Tokens.GetAccessTokenAsync(kit.Account);

        await Should.ThrowAsync<ZaloApiException>(act);
        oauth.Calls.ShouldBeEmpty();
    }

    [Fact]
    public async Task A_token_that_another_caller_already_replaced_is_returned_without_renewing()
    {
        var oauth = new FakeHttpHandler(_renewed);
        var kit = new ZaloTestKit(new FakeHttpHandler("{}"), oauth);

        var token = await kit.Tokens.RenewAsync(kit.Account.Id, "an-older-token");

        token.ShouldBe(ZaloTestKit.AccessToken);
        oauth.Calls.ShouldBeEmpty();
    }

    [Fact]
    public async Task Without_a_refresh_token_a_refused_token_needs_authorization()
    {
        var kit = new ZaloTestKit(
            new FakeHttpHandler("{}"),
            new FakeHttpHandler(_renewed),
            refreshToken: string.Empty);

        var act = () => kit.Tokens.RenewAsync(kit.Account.Id, ZaloTestKit.AccessToken);

        await Should.ThrowAsync<ZaloApiException>(act);
        await kit.Writer.Received(1).RequireReauthorizationAsync(kit.Account.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_cached_state_decides_before_the_account_is_looked_at()
    {
        var kit = new ZaloTestKit(
            new FakeHttpHandler("{}"),
            new FakeHttpHandler(_renewed),
            ZaloTestKit.Now.AddMinutes(10));
        var cache = Substitute.For<ICacheService>();
        var fresh = new ZaloTokenState(
            TestSecrets.Protector.Protect("cached-access"),
            TestSecrets.Protector.Protect("cached-refresh"),
            ZaloTestKit.Now.AddHours(20),
            false);
        cache.GetAsync<ZaloTokenState>(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(fresh);
        var tokens = new ZaloTokenProvider(
            Substitute.For<NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis.IZaloOAuthApi>(),
            kit.Accounts,
            kit.Writer,
            TestSecrets.Protector,
            new FixedTimeProvider(ZaloTestKit.Now),
            new ZaloOptions(),
            new ListLogger<ZaloTokenProvider>(),
            cache);

        var token = await tokens.GetAccessTokenAsync(kit.Account);

        token.ShouldBe("cached-access");
    }
}
