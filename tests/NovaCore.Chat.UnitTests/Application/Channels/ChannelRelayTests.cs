using Microsoft.Extensions.Logging.Abstractions;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Contacts;
using NovaCore.Chat.Application.Abstractions.Persistence.Messages;
using NovaCore.Chat.Application.Abstractions.Realtime;
using NovaCore.Chat.Application.Common;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;
using NovaCore.Chat.Domain.Messages;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.UnitTests.Application.Channels;

public class ChannelRelayTests
{
    private readonly IContactReadService _contacts = Substitute.For<IContactReadService>();
    private readonly IChannelAccountReadService _accounts = Substitute.For<IChannelAccountReadService>();
    private readonly IChannelMessageService _sender = Substitute.For<IChannelMessageService>();
    private readonly IMessageWriteService _messages = Substitute.For<IMessageWriteService>();
    private readonly IChatNotifier _notifier = Substitute.For<IChatNotifier>();
    private readonly Contact _contact = Contact.CreateExternal(ContactChannel.Zalo, "u-1", "Lan");
    private readonly ChannelAccount _account = ChannelAccount.Create(
        ContactChannel.Zalo,
        "oa-1",
        "Shop",
        "app-1",
        "secret",
        "token",
        null);
    private readonly Conversation _conversation;
    private readonly Message _reply;

    public ChannelRelayTests()
    {
        var agent = Guid.CreateVersion7();
        _conversation = Conversation.CreateSupport(
            _contact.Id,
            _contact.Id,
            ParticipantKind.Guest,
            Guid.CreateVersion7(),
            null);
        _reply = Message.Create(
            _conversation.Id,
            2,
            agent,
            SenderType.User,
            new MessageDraft("c-1", MessageType.Text, "Chao ban"));
        _contacts.FindAsync(_contact.Id, Arg.Any<CancellationToken>())
            .Returns(_contact);
        _accounts.FindActiveByChannelAsync(ContactChannel.Zalo, Arg.Any<CancellationToken>())
            .Returns(_account);
        _messages.AddNoticeAsync(
                Arg.Any<Guid>(),
                Arg.Any<Guid?>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns(new SentMessage(_reply, _conversation, true));
    }

    private ChannelRelay Relay()
        => new(
            _contacts,
            _accounts,
            _sender,
            _messages,
            new NoticePublisher(_messages, _notifier),
            NullLogger<ChannelRelay>.Instance);

    [Fact]
    public async Task A_staff_reply_to_a_zalo_customer_is_sent_through_the_account()
    {
        await Relay().RelayAsync(_conversation, _reply);

        await _sender.Received(1).SendTextAsync(
            _account,
            "u-1",
            "Chao ban",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_message_of_the_customer_is_not_sent_back()
    {
        var own = Message.Create(
            _conversation.Id,
            3,
            _contact.Id,
            SenderType.Guest,
            new MessageDraft("c-2", MessageType.Text, "Xin chao"));

        await Relay().RelayAsync(_conversation, own);

        await _sender.DidNotReceiveWithAnyArgs().SendTextAsync(
            default!,
            default!,
            default!,
            default);
    }

    [Fact]
    public async Task A_web_customer_gets_no_relay()
    {
        var web = Contact.Create("Web");
        var conversation = Conversation.CreateSupport(
            web.Id,
            web.Id,
            ParticipantKind.Guest,
            Guid.CreateVersion7(),
            null);
        _contacts.FindAsync(web.Id, Arg.Any<CancellationToken>())
            .Returns(web);

        await Relay().RelayAsync(conversation, _reply);

        await _sender.DidNotReceiveWithAnyArgs().SendTextAsync(
            default!,
            default!,
            default!,
            default);
    }

    [Fact]
    public async Task A_refusal_posts_a_notice_instead_of_failing_the_reply()
    {
        _sender.SendTextAsync(
                Arg.Any<ChannelAccount>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns<Task<string?>>(_ => throw new InvalidOperationException("refused"));

        await Relay().RelayAsync(_conversation, _reply);

        await _messages.Received(1).AddNoticeAsync(
            _conversation.Id,
            null,
            "channel.delivery-failed:Zalo",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_missing_account_also_posts_the_notice()
    {
        _accounts.FindActiveByChannelAsync(ContactChannel.Zalo, Arg.Any<CancellationToken>())
            .Returns((ChannelAccount?)null);

        await Relay().RelayAsync(_conversation, _reply);

        await _messages.Received(1).AddNoticeAsync(
            _conversation.Id,
            null,
            "channel.delivery-failed:Zalo",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_refusal_with_a_known_reason_posts_a_notice_that_names_it()
    {
        _sender.SendTextAsync(
                Arg.Any<ChannelAccount>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns<Task<string?>>(_ => throw new ChannelDeliveryException(
                ChannelFailureReason.OutsideMessagingWindow,
                -230,
                "no interaction"));

        await Relay().RelayAsync(_conversation, _reply);

        await _messages.Received(1).AddNoticeAsync(
            _conversation.Id,
            null,
            "channel.delivery-failed.outside-window:Zalo",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_id_the_channel_gave_the_message_is_saved()
    {
        _sender.SendTextAsync(
                Arg.Any<ChannelAccount>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns("zalo-m-1");

        await Relay().RelayAsync(_conversation, _reply);

        await _messages.Received(1).LinkExternalMessageAsync(
            _reply.Id,
            "zalo-m-1",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_failure_to_save_the_id_does_not_look_like_a_failed_delivery()
    {
        _sender.SendTextAsync(
                Arg.Any<ChannelAccount>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns("zalo-m-1");
        _messages.LinkExternalMessageAsync(
                Arg.Any<Guid>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>())
            .Returns<Task>(_ => throw new InvalidOperationException("db down"));

        await Relay().RelayAsync(_conversation, _reply);

        await _messages.DidNotReceiveWithAnyArgs().AddNoticeAsync(
            default,
            default,
            default!,
            default);
    }
}
