using System.Security.Cryptography;
using System.Text;

using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Interceptors;
using NovaCore.Chat.UnitTests.Support;

using Refit;

namespace NovaCore.Chat.UnitTests.Infrastructure.ExternalApis;

public class ZaloServiceTests
{
    private const string _token = "secret-access-token";
    private const string _ok = """{"error":0,"message":"Success","data":{"message_id":"m-9"}}""";

    private readonly ListLogger<ZaloRawLogHandler> _logger = new();
    private readonly ChannelAccount _account = ChannelAccount.Create(
        ContactChannel.Zalo,
        "oa-1",
        "Shop",
        "app-1",
        "secret",
        _token,
        null);

    [Fact]
    public async Task A_text_is_sent_with_the_token_in_the_header_and_the_raw_traffic_is_logged_without_it()
    {
        var fake = new FakeHttpHandler(_ok);
        var service = CreateService(fake);

        await service.SendTextAsync(_account, "u-1", "Xin chao");

        var call = fake.Calls.ShouldHaveSingleItem();
        call.Request.Headers.GetValues("access_token").ShouldBe([_token]);
        call.Body.ShouldContain("\"user_id\":\"u-1\"");
        var logs = string.Join("\n", _logger.Entries.Select(e => e.Message));
        logs.ShouldContain("Xin chao");
        logs.ShouldContain("m-9");
        logs.ShouldNotContain(_token);
    }

    [Fact]
    public async Task An_error_in_the_body_fails_the_send_with_its_code_and_is_still_logged()
    {
        var service = CreateService(new FakeHttpHandler("""{"error":-233,"message":"user not found"}"""));

        var act = () => service.SendTextAsync(_account, "u-1", "Xin chao");

        var exception = await Should.ThrowAsync<ZaloApiException>(act);
        exception.Code.ShouldBe(-233);
        _logger.Entries.ShouldContain(e => e.Message.Contains("user not found"));
    }

    [Fact]
    public async Task A_text_over_the_limit_is_refused_before_any_call()
    {
        var fake = new FakeHttpHandler(_ok);
        var service = CreateService(fake);

        var act = () => service.SendTextAsync(_account, "u-1", new string('a', ZaloConstants.MaxTextLength + 1));

        await Should.ThrowAsync<InvalidOperationException>(act);
        fake.Calls.ShouldBeEmpty();
    }

    [Fact]
    public async Task The_profile_of_a_customer_is_read_from_the_user_detail()
    {
        var fake = new FakeHttpHandler("""{"error":0,"data":{"user_id":"u-1","display_name":"Lan","avatar":"https://a/b.jpg"}}""");
        var service = CreateService(fake);

        var profile = await service.GetUserProfileAsync(_account, "u-1");

        profile.ShouldNotBeNull();
        profile.Name.ShouldBe("Lan");
        profile.AvatarUrl.ShouldBe("https://a/b.jpg");
        Uri.UnescapeDataString(fake.Calls[0].Request.RequestUri!.Query).ShouldContain("""{"user_id":"u-1"}""");
    }

    [Fact]
    public async Task A_customer_without_a_name_has_no_profile()
    {
        var service = CreateService(new FakeHttpHandler("""{"error":0,"data":{"user_id":"u-1","display_name":""}}"""));

        var profile = await service.GetUserProfileAsync(_account, "u-1");

        profile.ShouldBeNull();
    }

    [Fact]
    public void The_signature_of_app_id_body_timestamp_and_secret_is_accepted()
    {
        var service = CreateService(new FakeHttpHandler(_ok));
        var signature = Sign("app-1{body}123secret");

        service.IsValidSignature(_account, "{body}", "123", signature).ShouldBeTrue();
        service.IsValidSignature(_account, "{body}", "123", $"mac={signature}").ShouldBeTrue();
    }

    [Fact]
    public void A_changed_body_or_wrong_secret_is_rejected()
    {
        var service = CreateService(new FakeHttpHandler(_ok));
        var signature = Sign("app-1{body}123secret");

        service.IsValidSignature(_account, "{other}", "123", signature).ShouldBeFalse();
        service.IsValidSignature(_account, "{body}", "123", "").ShouldBeFalse();
        service.IsValidSignature(_account, "{body}", "123", Sign("app-1{body}123wrong")).ShouldBeFalse();
    }

    [Fact]
    public async Task A_rate_limit_answer_is_retried_until_it_passes()
    {
        var fake = new FakeHttpHandler("""{"error":-32,"message":"limit"}""", _ok);
        var service = CreateService(fake);

        await service.SendTextAsync(_account, "u-1", "Xin chao");

        fake.Calls.Count.ShouldBe(2);
    }

    [Fact]
    public async Task A_rate_limit_that_never_clears_stops_after_the_retries_and_fails()
    {
        var fake = new FakeHttpHandler("""{"error":-32,"message":"limit"}""");
        var service = CreateService(fake);

        var act = () => service.SendTextAsync(_account, "u-1", "Xin chao");

        var exception = await Should.ThrowAsync<ZaloApiException>(act);
        exception.Code.ShouldBe(ZaloErrorCodes.RateLimited);
        fake.Calls.Count.ShouldBe(3);
    }

    private static string Sign(string text)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();

    private ZaloService CreateService(FakeHttpHandler fake)
    {
        var options = new ZaloOptions
        {
            RateLimitDelay = TimeSpan.Zero,
            RateLimitRetries = 2,
        };
        var log = new ZaloRawLogHandler(_logger) { InnerHandler = fake };
        var limit = new ZaloRateLimitHandler(options, new ListLogger<ZaloRateLimitHandler>()) { InnerHandler = log };
        var client = new HttpClient(limit) { BaseAddress = new Uri(options.ApiUrl) };

        return new ZaloService(RestService.For<IZaloOaApiV3>(client));
    }
}
