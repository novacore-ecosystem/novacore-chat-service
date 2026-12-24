using System.Text.Json;

using NovaCore.Chat.Application.Webhooks;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.UnitTests.Application.Webhooks;

public class WebhookEventRegistryTests
{
    private readonly WebhookEventRegistry _registry = WebhookEventRegistry.FromAssembly(
        typeof(WebhookEventRegistryTests).Assembly);

    [Fact]
    public void A_declared_event_is_found_by_channel_and_name()
    {
        var reader = _registry.Find(ContactChannel.Facebook, "test_ping");

        reader.ShouldNotBeNull();
        using var document = JsonDocument.Parse("""{ "account": "a-1" }""");
        var read = reader(document.RootElement);
        read.ShouldBeOfType<PingEvent>().AccountId.ShouldBe("a-1");
    }

    [Fact]
    public void An_event_name_of_another_channel_is_not_found()
    {
        _registry.Find(ContactChannel.Zalo, "test_ping").ShouldBeNull();
    }

    [Fact]
    public void An_unknown_event_name_is_not_found()
    {
        _registry.Find(ContactChannel.Facebook, "nothing").ShouldBeNull();
    }

    [Fact]
    public void A_reader_gives_null_when_the_body_lacks_the_data()
    {
        var reader = _registry.Find(ContactChannel.Facebook, "test_ping");

        using var document = JsonDocument.Parse("{}");
        reader!(document.RootElement).ShouldBeNull();
    }

    public sealed record PingEvent(string AccountId) : IWebhookEvent<PingEvent>
    {
        public string Timestamp => "1";

        public static ContactChannel Channel => ContactChannel.Facebook;

        public static string EventName => "test_ping";

        public static PingEvent? Read(JsonElement root)
        {
            var found = root.TryGetProperty("account", out var account);

            return found ? new PingEvent(account.GetString() ?? "") : null;
        }
    }
}
