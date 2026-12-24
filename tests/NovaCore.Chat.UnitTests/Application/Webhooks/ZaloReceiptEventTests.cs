using System.Text.Json;

using MediatR;

using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;
using NovaCore.Chat.Application.Webhooks.Zalo.Events.UserReceivedMessage;
using NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSeenMessage;

namespace NovaCore.Chat.UnitTests.Application.Webhooks;

public class ZaloReceiptEventTests
{
    private const string _seen = """
        {
          "event_name": "user_seen_message",
          "timestamp": "1700000000000",
          "sender": { "id": "oa-1" },
          "recipient": { "id": "u-1" },
          "message": { "msg_ids": ["m-1", "m-2"] }
        }
        """;

    private const string _received = """
        {
          "event_name": "user_received_message",
          "timestamp": "1700000000000",
          "sender": { "id": "oa-1" },
          "recipient": { "id": "u-1" },
          "message": { "msg_id": "m-1" }
        }
        """;

    [Fact]
    public void A_seen_event_names_the_account_the_customer_and_every_message()
    {
        using var document = JsonDocument.Parse(_seen);

        var read = OnZaloUserSeenMessageEvent.Read(document.RootElement);

        read.ShouldNotBeNull();
        read.AccountId.ShouldBe("oa-1");
        read.UserId.ShouldBe("u-1");
        read.MessageIds.ShouldBe(["m-1", "m-2"]);
    }

    [Fact]
    public void A_received_event_names_the_account_the_customer_and_the_message()
    {
        using var document = JsonDocument.Parse(_received);

        var read = OnZaloUserReceivedMessageEvent.Read(document.RootElement);

        read.ShouldNotBeNull();
        read.AccountId.ShouldBe("oa-1");
        read.UserId.ShouldBe("u-1");
        read.MessageId.ShouldBe("m-1");
    }

    [Theory]
    [InlineData("""{"sender":{"id":"oa"},"recipient":{"id":"u"},"message":{"msg_ids":[]}}""")]
    [InlineData("""{"sender":{"id":"oa"},"recipient":{"id":"u"},"message":{}}""")]
    [InlineData("{}")]
    public void A_seen_body_without_messages_is_not_read(string body)
    {
        using var document = JsonDocument.Parse(body);

        OnZaloUserSeenMessageEvent.Read(document.RootElement).ShouldBeNull();
    }

    [Fact]
    public async Task A_seen_event_becomes_one_read_receipt_command()
    {
        var sender = Substitute.For<ISender>();
        var notification = new OnZaloUserSeenMessageEvent(
            "oa-1",
            "u-1",
            ["m-1", "m-2"],
            "1");

        await new OnZaloUserSeenMessageHandler(sender).Handle(notification);

        await sender.Received(1).Send(
            Arg.Is<ReceiveChannelReceiptCommand>(x => x!.Kind == ChannelReceiptKind.Read
                && x.UserExternalId == "u-1"
                && x.ExternalMessageIds.SequenceEqual(new[] { "m-1", "m-2" })),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_received_event_becomes_one_delivered_receipt_command()
    {
        var sender = Substitute.For<ISender>();
        var notification = new OnZaloUserReceivedMessageEvent(
            "oa-1",
            "u-1",
            "m-1",
            "1");

        await new OnZaloUserReceivedMessageHandler(sender).Handle(notification);

        await sender.Received(1).Send(
            Arg.Is<ReceiveChannelReceiptCommand>(x => x!.Kind == ChannelReceiptKind.Delivered
                && x.ExternalMessageIds.SequenceEqual(new[] { "m-1" })),
            Arg.Any<CancellationToken>());
    }
}
