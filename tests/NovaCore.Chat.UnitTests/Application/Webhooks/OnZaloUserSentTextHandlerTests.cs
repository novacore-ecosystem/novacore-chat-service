using MediatR;

using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelMessage;
using NovaCore.Chat.Application.Webhooks.Zalo.Events.UserSentText;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.UnitTests.Application.Webhooks;

public class OnZaloUserSentTextHandlerTests
{
    [Fact]
    public async Task The_text_becomes_one_receive_channel_message_command()
    {
        var sender = Substitute.For<ISender>();
        var handler = new OnZaloUserSentTextHandler(sender);
        var notification = new OnZaloUserSentTextEvent(
            "oa-1",
            "u-1",
            "Lan",
            "m-1",
            "Xin chao",
            "1700000000000");

        await handler.Handle(notification);

        var expected = new ReceiveChannelMessageCommand(
            ContactChannel.Zalo,
            "oa-1",
            "u-1",
            "Lan",
            "m-1",
            "Xin chao");
        await sender.Received(1).Send(expected, Arg.Any<CancellationToken>());
    }
}
