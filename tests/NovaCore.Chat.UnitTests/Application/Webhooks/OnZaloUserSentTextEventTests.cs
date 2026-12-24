using System.Text.Json;

using NovaCore.Chat.Application.Webhooks;
using NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSentText;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.UnitTests.Application.Webhooks;

public class OnZaloUserSentTextEventTests
{
    private const string _body = """
        {
          "event_name": "user_send_text",
          "app_id": "app-1",
          "timestamp": "1700000000000",
          "sender": { "id": "u-1", "display_name": "Lan" },
          "recipient": { "id": "oa-1" },
          "message": { "msg_id": "m-1", "text": "Xin chao" }
        }
        """;

    [Fact]
    public void A_text_message_of_a_customer_is_read()
    {
        using var document = JsonDocument.Parse(_body);

        var read = OnZaloUserSentTextEvent.Read(document.RootElement);

        read.ShouldNotBeNull();
        read.AccountId.ShouldBe("oa-1");
        read.SenderId.ShouldBe("u-1");
        read.SenderName.ShouldBe("Lan");
        read.MessageId.ShouldBe("m-1");
        read.Text.ShouldBe("Xin chao");
        read.Timestamp.ShouldBe("1700000000000");
    }

    [Theory]
    [InlineData("""{"sender":{"id":"u"},"recipient":{"id":"oa"},"message":{"msg_id":"m"}}""")]
    [InlineData("""{"sender":{"id":"u"},"recipient":{"id":"oa"},"message":{"text":"hi"}}""")]
    [InlineData("""{"sender":{},"recipient":{"id":"oa"},"message":{"msg_id":"m","text":"hi"}}""")]
    [InlineData("{}")]
    public void A_body_that_lacks_a_part_is_not_read(string body)
    {
        using var document = JsonDocument.Parse(body);

        OnZaloUserSentTextEvent.Read(document.RootElement).ShouldBeNull();
    }

    [Fact]
    public void The_event_is_found_by_its_zalo_name()
    {
        var registry = WebhookEventRegistry.FromAssembly(typeof(OnZaloUserSentTextEvent).Assembly);

        registry.Find(ContactChannel.Zalo, "user_send_text").ShouldNotBeNull();
    }
}
