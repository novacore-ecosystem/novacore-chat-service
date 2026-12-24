using NovaCore.Chat.Application.Abstractions.Channels;
using System.Security.Cryptography;
using System.Text;

using NovaCore.Chat.Infrastructure.ExternalApis.Zalo;
using NovaCore.Chat.UnitTests.Support;

namespace NovaCore.Chat.UnitTests.Infrastructure.ExternalApis;

public class ZaloServiceTests
{
    private const string _ok = """{"error":0,"message":"Success","data":{"message_id":"m-9"}}""";

    [Fact]
    public async Task A_text_is_sent_with_the_token_in_the_header_and_the_raw_traffic_is_logged_without_it()
    {
        var api = new FakeHttpHandler(_ok);
        var kit = new ZaloTestKit(api);

        await kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        var call = api.Calls.ShouldHaveSingleItem();
        call.Request.Headers.GetValues("access_token").ShouldBe([ZaloTestKit.AccessToken]);
        call.Body.ShouldContain("\"user_id\":\"u-1\"");
        var logs = string.Join("\n", kit.ApiLogger.Entries.Select(e => e.Message));
        logs.ShouldContain("Xin chao");
        logs.ShouldContain("m-9");
        logs.ShouldNotContain(ZaloTestKit.AccessToken);
    }

    [Fact]
    public async Task An_error_in_the_body_fails_the_send_with_its_code_and_is_still_logged()
    {
        var kit = new ZaloTestKit(new FakeHttpHandler("""{"error":-233,"message":"user not found"}"""));

        var act = () => kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        var exception = await Should.ThrowAsync<ZaloApiException>(act);
        exception.Code.ShouldBe(-233);
        kit.ApiLogger.Entries.ShouldContain(e => e.Message.Contains("user not found"));
    }

    [Fact]
    public async Task A_text_over_the_limit_is_refused_before_any_call()
    {
        var api = new FakeHttpHandler(_ok);
        var kit = new ZaloTestKit(api);

        var act = () => kit.Service.SendTextAsync(kit.Account, "u-1", new string('a', ZaloConstants.MaxTextLength + 1));

        await Should.ThrowAsync<InvalidOperationException>(act);
        api.Calls.ShouldBeEmpty();
    }

    [Fact]
    public async Task The_profile_of_a_customer_is_read_from_the_user_detail()
    {
        var api = new FakeHttpHandler("""{"error":0,"data":{"user_id":"u-1","display_name":"Lan","avatar":"https://a/b.jpg"}}""");
        var kit = new ZaloTestKit(api);

        var profile = await kit.Service.GetUserProfileAsync(kit.Account, "u-1");

        profile.ShouldNotBeNull();
        profile.Name.ShouldBe("Lan");
        profile.AvatarUrl.ShouldBe("https://a/b.jpg");
        Uri.UnescapeDataString(api.Calls[0].Request.RequestUri!.Query).ShouldContain("""{"user_id":"u-1"}""");
    }

    [Fact]
    public async Task A_customer_without_a_name_has_no_profile()
    {
        var kit = new ZaloTestKit(new FakeHttpHandler("""{"error":0,"data":{"user_id":"u-1","display_name":""}}"""));

        var profile = await kit.Service.GetUserProfileAsync(kit.Account, "u-1");

        profile.ShouldBeNull();
    }

    [Fact]
    public void The_signature_of_app_id_body_timestamp_and_secret_is_accepted()
    {
        var kit = new ZaloTestKit(new FakeHttpHandler(_ok));
        var signature = Sign("app-1{body}123secret");

        kit.Service.IsValidSignature(kit.Account, "{body}", "123", signature).ShouldBeTrue();
        kit.Service.IsValidSignature(kit.Account, "{body}", "123", $"mac={signature}").ShouldBeTrue();
    }

    [Fact]
    public void A_changed_body_or_wrong_secret_is_rejected()
    {
        var kit = new ZaloTestKit(new FakeHttpHandler(_ok));
        var signature = Sign("app-1{body}123secret");

        kit.Service.IsValidSignature(kit.Account, "{other}", "123", signature).ShouldBeFalse();
        kit.Service.IsValidSignature(kit.Account, "{body}", "123", "").ShouldBeFalse();
        kit.Service.IsValidSignature(kit.Account, "{body}", "123", Sign("app-1{body}123wrong")).ShouldBeFalse();
    }

    [Fact]
    public async Task A_rate_limit_answer_is_retried_until_it_passes()
    {
        var api = new FakeHttpHandler("""{"error":-32,"message":"limit"}""", _ok);
        var kit = new ZaloTestKit(api);

        await kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        api.Calls.Count.ShouldBe(2);
    }

    [Fact]
    public async Task A_rate_limit_that_never_clears_stops_after_the_retries_and_fails()
    {
        var api = new FakeHttpHandler("""{"error":-32,"message":"limit"}""");
        var kit = new ZaloTestKit(api);

        var act = () => kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        var exception = await Should.ThrowAsync<ZaloApiException>(act);
        exception.Code.ShouldBe(ZaloErrorCodes.RateLimited);
        api.Calls.Count.ShouldBe(3);
    }

    [Fact]
    public async Task A_refused_token_is_renewed_and_the_send_is_repeated_once()
    {
        var api = new FakeHttpHandler("""{"error":-216,"message":"Access token is invalid"}""", _ok);
        var oauth = new FakeHttpHandler("""{"access_token":"new-access","refresh_token":"new-refresh","expires_in":"90000"}""");
        var kit = new ZaloTestKit(api, oauth);

        await kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        api.Calls.Count.ShouldBe(2);
        api.Calls[1].Request.Headers.GetValues("access_token").ShouldBe(["new-access"]);
    }

    [Fact]
    public async Task Tokens_inside_an_answer_are_masked_in_the_log()
    {
        var api = new FakeHttpHandler("""{"error":0,"data":{"access_token":"leaked-value"}}""");
        var kit = new ZaloTestKit(api);

        await kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        var logs = string.Join("\n", kit.ApiLogger.Entries.Select(e => e.Message));
        logs.ShouldNotContain("leaked-value");
        logs.ShouldContain("\"access_token\":\"***\"");
    }

    [Fact]
    public async Task The_id_zalo_gives_the_message_is_returned()
    {
        var kit = new ZaloTestKit(new FakeHttpHandler(_ok));

        var id = await kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        id.ShouldBe("m-9");
    }

    [Theory]
    [InlineData(-230, ChannelFailureReason.OutsideMessagingWindow)]
    [InlineData(-232, ChannelFailureReason.OutsideMessagingWindow)]
    [InlineData(-213, ChannelFailureReason.CustomerUnreachable)]
    [InlineData(-32, ChannelFailureReason.RateLimited)]
    [InlineData(-210, ChannelFailureReason.InvalidMessage)]
    [InlineData(-321, ChannelFailureReason.QuotaOrBilling)]
    [InlineData(-999, ChannelFailureReason.Unknown)]
    public async Task A_refusal_carries_the_reason_of_its_code(
        int code,
        ChannelFailureReason reason)
    {
        var kit = new ZaloTestKit(new FakeHttpHandler($"{{\"error\":{code},\"message\":\"x\"}}"));

        var act = () => kit.Service.SendTextAsync(kit.Account, "u-1", "Xin chao");

        var exception = await Should.ThrowAsync<ChannelDeliveryException>(act);
        exception.Reason.ShouldBe(reason);
        exception.Code.ShouldBe(code);
    }

    private static string Sign(string text)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
}
