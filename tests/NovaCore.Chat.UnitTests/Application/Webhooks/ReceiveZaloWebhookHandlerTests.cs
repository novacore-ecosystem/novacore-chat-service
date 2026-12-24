using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using MediatR;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Application.Webhooks;
using NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSentText;
using NovaCore.Chat.Application.Webhooks.Zalo.ReceiveZaloWebhook;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.UnitTests.Support;

namespace NovaCore.Chat.UnitTests.Application.Webhooks;

public class ReceiveZaloWebhookHandlerTests
{
    private const string _textBody = """
        {
          "event_name": "user_send_text",
          "timestamp": "1700000000000",
          "sender": { "id": "u-1", "display_name": "Lan" },
          "recipient": { "id": "oa-1" },
          "message": { "msg_id": "m-1", "text": "Xin chao" }
        }
        """;

    private readonly IChannelAccountReadService _accounts = Substitute.For<IChannelAccountReadService>();
    private readonly IChannelSignatureVerifier _verifier = Substitute.For<IChannelSignatureVerifier>();
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();
    private readonly ChannelAccount _account = ChannelAccount.Create(
        ContactChannel.Zalo,
        "oa-1",
        "Shop",
        "app-1",
        "secret",
        "token",
        null);
    private readonly ReceiveZaloWebhookHandler _handler;

    public ReceiveZaloWebhookHandlerTests()
    {
        _accounts.FindActiveAsync(ContactChannel.Zalo, "oa-1", Arg.Any<CancellationToken>())
            .Returns(_account);
        _verifier.IsValid(_account, _textBody, "1700000000000", "sig")
            .Returns(true);

        var registry = WebhookEventRegistry.FromAssembly(typeof(OnZaloUserSentTextEvent).Assembly);
        _handler = new ReceiveZaloWebhookHandler(
            registry,
            _accounts,
            _verifier,
            _publisher,
            NullLogger<ReceiveZaloWebhookHandler>.Instance);
    }

    [Fact]
    public async Task A_signed_text_message_is_published_as_its_event()
    {
        var accepted = await _handler.Handle(new ReceiveZaloWebhookCommand(_textBody, "sig"));

        accepted.ShouldBeTrue();
        await _publisher.Received(1).Publish(
            Arg.Is<IWebhookEvent>(x => x is OnZaloUserSentTextEvent
                && ((OnZaloUserSentTextEvent)x).MessageId == "m-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_wrong_signature_is_refused_and_nothing_is_published()
    {
        var accepted = await _handler.Handle(new ReceiveZaloWebhookCommand(_textBody, "forged"));

        accepted.ShouldBeFalse();
        await _publisher.DidNotReceiveWithAnyArgs().Publish(default(IWebhookEvent)!, default);
    }

    [Fact]
    public async Task An_unknown_account_is_refused()
    {
        _accounts.FindActiveAsync(ContactChannel.Zalo, "oa-1", Arg.Any<CancellationToken>())
            .Returns((ChannelAccount?)null);

        var accepted = await _handler.Handle(new ReceiveZaloWebhookCommand(_textBody, "sig"));

        accepted.ShouldBeFalse();
    }

    [Theory]
    [InlineData("""{"event_name":"follow","recipient":{"id":"oa-1"}}""")]
    [InlineData("""{"event_name":"user_send_text","sender":{"id":"u"},"recipient":{"id":"oa-1"},"message":{"msg_id":"m"}}""")]
    [InlineData("not json")]
    [InlineData("[]")]
    public async Task What_is_not_handled_is_accepted_without_a_lookup(string body)
    {
        var accepted = await _handler.Handle(new ReceiveZaloWebhookCommand(body, "sig"));

        accepted.ShouldBeTrue();
        await _accounts.DidNotReceiveWithAnyArgs().FindActiveAsync(default, default!, default);
        await _publisher.DidNotReceiveWithAnyArgs().Publish(default(IWebhookEvent)!, default);
    }

    [Theory]
    [InlineData(_textBody, "sig")]
    [InlineData("""{"event_name":"follow","recipient":{"id":"oa-1"}}""", "sig")]
    [InlineData("not json", "sig")]
    [InlineData(_textBody, "forged")]
    public async Task The_raw_body_is_logged_whatever_the_outcome(string body, string signature)
    {
        var logger = new ListLogger<ReceiveZaloWebhookHandler>();
        var handler = new ReceiveZaloWebhookHandler(
            WebhookEventRegistry.FromAssembly(typeof(OnZaloUserSentTextEvent).Assembly),
            _accounts,
            _verifier,
            _publisher,
            logger);

        await handler.Handle(new ReceiveZaloWebhookCommand(body, signature));

        logger.Entries.ShouldContain(e => e.Level == LogLevel.Information
            && e.Message.Contains(body)
            && e.Message.Contains(signature));
    }
}
