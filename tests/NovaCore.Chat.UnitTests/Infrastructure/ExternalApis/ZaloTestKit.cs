using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Interceptors;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Tokens;
using NovaCore.Chat.UnitTests.Support;

using Refit;

namespace NovaCore.Chat.UnitTests.Infrastructure.ExternalApis;

/// <summary>
/// Builds a Zalo adapter and token provider on fake HTTP handlers and fake storage
/// </summary>
public sealed class ZaloTestKit
{
    public static readonly DateTimeOffset Now = new(2026, 12, 25, 0, 0, 0, TimeSpan.Zero);

    public const string AccessToken = "secret-access-token";
    public const string RefreshToken = "secret-refresh-token";

    public ListLogger<ZaloRawLogHandler> ApiLogger { get; } = new();
    public IChannelAccountReadService Accounts { get; } = Substitute.For<IChannelAccountReadService>();
    public IChannelAccountWriteService Writer { get; } = Substitute.For<IChannelAccountWriteService>();
    public ChannelAccount Account { get; }
    public ZaloService Service { get; }
    public ZaloTokenProvider Tokens { get; }

    public ZaloTestKit(
        FakeHttpHandler api,
        FakeHttpHandler? oauth = null,
        DateTimeOffset? expiresAt = null,
        string refreshToken = RefreshToken)
    {
        var protector = TestSecrets.Protector;
        Account = ChannelAccount.Create(
            ContactChannel.Zalo,
            "oa-1",
            "Shop",
            "app-1",
            protector.Protect("secret"),
            protector.Protect(AccessToken),
            null);
        Account.SetTokens(
            protector.Protect(AccessToken),
            string.IsNullOrEmpty(refreshToken) ? null : protector.Protect(refreshToken),
            expiresAt ?? Now.AddHours(20),
            Now);
        Accounts.FindAsync(Account.Id, Arg.Any<CancellationToken>()).Returns(Account);

        var options = new ZaloOptions
        {
            RateLimitDelay = TimeSpan.Zero,
            RateLimitRetries = 2,
        };
        var log = new ZaloRawLogHandler(ApiLogger) { InnerHandler = api };
        var limit = new ZaloRateLimitHandler(options, new ListLogger<ZaloRateLimitHandler>()) { InnerHandler = log };
        var apiClient = new HttpClient(limit) { BaseAddress = new Uri(options.ApiUrl) };
        var oauthClient = new HttpClient(oauth ?? new FakeHttpHandler("{}")) { BaseAddress = new Uri(options.OAuthUrl) };

        Tokens = new ZaloTokenProvider(
            RestService.For<IZaloOAuthApi>(oauthClient),
            Accounts,
            Writer,
            protector,
            new FixedTimeProvider(Now),
            options,
            new ListLogger<ZaloTokenProvider>());
        Service = new ZaloService(
            RestService.For<IZaloOaApiV3>(apiClient),
            Tokens,
            protector);
    }
}
