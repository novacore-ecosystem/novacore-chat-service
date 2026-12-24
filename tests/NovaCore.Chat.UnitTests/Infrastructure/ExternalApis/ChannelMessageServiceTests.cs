using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Infrastructure.ExternalApis.Channels;

namespace NovaCore.Chat.UnitTests.Infrastructure.ExternalApis;

public class ChannelMessageServiceTests
{
    private readonly IChannelMessenger _zalo = Substitute.For<IChannelMessenger>();
    private readonly ChannelMessageService _service;

    public ChannelMessageServiceTests()
    {
        _zalo.Channel.Returns(ContactChannel.Zalo);
        _service = new ChannelMessageService(new ChannelMessengerResolver([_zalo]));
    }

    [Fact]
    public async Task A_message_goes_to_the_adapter_of_the_account_channel()
    {
        var account = CreateAccount(ContactChannel.Zalo);

        await _service.SendTextAsync(account, "u-1", "Xin chao");

        await _zalo.Received(1).SendTextAsync(
            account,
            "u-1",
            "Xin chao",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_channel_without_an_adapter_is_refused()
    {
        var account = CreateAccount(ContactChannel.Facebook);

        var act = () => _service.SendTextAsync(account, "u-1", "Xin chao");

        await Should.ThrowAsync<NotSupportedException>(act);
    }

    [Fact]
    public async Task A_profile_is_read_through_the_adapter_of_the_account_channel()
    {
        var account = CreateAccount(ContactChannel.Zalo);
        var profile = new ChannelUserProfile("u-1", "Lan", null);
        _zalo.GetUserProfileAsync(account, "u-1", Arg.Any<CancellationToken>()).Returns(profile);

        var result = await _service.GetUserProfileAsync(account, "u-1");

        result.ShouldBe(profile);
    }

    private static ChannelAccount CreateAccount(ContactChannel channel) => ChannelAccount.Create(
        channel,
        "page-1",
        "Shop",
        "app-1",
        "secret",
        "token",
        null);
}
