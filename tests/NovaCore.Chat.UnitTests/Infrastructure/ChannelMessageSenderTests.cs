using System.Net;
using System.Text;

using Microsoft.Extensions.Logging;

using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Infrastructure.Channels;
using NovaCore.Chat.UnitTests.Support;

namespace NovaCore.Chat.UnitTests.Infrastructure;

public class ChannelMessageSenderTests
{
    private const string _token = "secret-access-token";

    private readonly ListLogger<ChannelMessageSender> _logger = new();
    private readonly ChannelAccount _account = ChannelAccount.Create(
        ContactChannel.Zalo,
        "oa-1",
        "Shop",
        "app-1",
        "secret",
        _token,
        null);

    [Fact]
    public async Task The_request_and_the_raw_answer_are_logged_without_the_token()
    {
        var sender = CreateSender("""{"error":0,"message":"Success","data":{"message_id":"m-9"}}""");

        await sender.SendTextAsync(_account, "u-1", "Xin chao");

        var logs = string.Join("\n", _logger.Entries.Select(e => e.Message));
        logs.ShouldContain("Xin chao");
        logs.ShouldContain("m-9");
        logs.ShouldNotContain(_token);
    }

    [Fact]
    public async Task An_error_in_the_body_fails_the_send_and_the_answer_is_still_logged()
    {
        var sender = CreateSender("""{"error":-233,"message":"user not found"}""");

        var act = () => sender.SendTextAsync(_account, "u-1", "Xin chao");

        await Should.ThrowAsync<InvalidOperationException>(act);
        _logger.Entries.ShouldContain(e => e.Message.Contains("user not found"));
    }

    private ChannelMessageSender CreateSender(string answer)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(ChannelMessageSender.ClientName)
            .Returns(new HttpClient(new FakeHandler(answer)));

        return new ChannelMessageSender(factory, _logger);
    }

    private sealed class FakeHandler(string answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken ct)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(answer, Encoding.UTF8, "application/json"),
            });
        }
    }
}
