using NovaCore.Chat.Application.Features.Webhooks.Zalo;

namespace NovaCore.Chat.UnitTests.Application.Webhooks;

public class ZaloTextEventTests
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
        var parsed = ZaloTextEvent.Parse(_body);

        parsed.ShouldNotBeNull();
        parsed.AccountId.ShouldBe("oa-1");
        parsed.SenderId.ShouldBe("u-1");
        parsed.SenderName.ShouldBe("Lan");
        parsed.MessageId.ShouldBe("m-1");
        parsed.Text.ShouldBe("Xin chao");
        parsed.Timestamp.ShouldBe("1700000000000");
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("""{"event_name":"follow"}""")]
    [InlineData("""{"event_name":"user_send_text","sender":{"id":"u"},"recipient":{"id":"oa"},"message":{"msg_id":"m"}}""")]
    public void Anything_else_is_ignored(string body)
    {
        ZaloTextEvent.Parse(body).ShouldBeNull();
    }
}
