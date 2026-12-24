using Microsoft.Extensions.Logging.Abstractions;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Configuration;
using NovaCore.Chat.Application.Abstractions.Persistence.Contacts;
using NovaCore.Chat.Application.Abstractions.Persistence.Conversations;
using NovaCore.Chat.Application.Abstractions.Persistence.Messages;
using NovaCore.Chat.Application.Abstractions.Realtime;
using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelMessage;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;
using NovaCore.Chat.Domain.Messages;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;
using NovaCore.Chat.Domain.Queues;
using NovaCore.Chat.Domain.Queues.ValueObjects;

namespace NovaCore.Chat.UnitTests.Application.Channels;

public class ReceiveChannelMessageTests
{
    private readonly IChannelAccountReadService _accounts = Substitute.For<IChannelAccountReadService>();
    private readonly IContactReadService _contactReader = Substitute.For<IContactReadService>();
    private readonly IContactWriteService _contactWriter = Substitute.For<IContactWriteService>();
    private readonly ISupportSetupReadService _setup = Substitute.For<ISupportSetupReadService>();
    private readonly IConversationReadService _conversationReader = Substitute.For<IConversationReadService>();
    private readonly IConversationWriteService _conversationWriter = Substitute.For<IConversationWriteService>();
    private readonly IMessageWriteService _messages = Substitute.For<IMessageWriteService>();
    private readonly IChatNotifier _notifier = Substitute.For<IChatNotifier>();
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();
    private readonly IChannelMessageService _channels = Substitute.For<IChannelMessageService>();
    private readonly ChannelAccount _account = ChannelAccount.Create(
        ContactChannel.Zalo,
        "oa-1",
        "Shop",
        "app-1",
        "secret",
        "token",
        null);
    private readonly ReceiveChannelMessageCommand _command = new(
        ContactChannel.Zalo,
        "oa-1",
        "u-1",
        "Lan",
        "m-1",
        "Xin chao");

    public ReceiveChannelMessageTests()
    {
        _accounts.FindActiveAsync(ContactChannel.Zalo, "oa-1", Arg.Any<CancellationToken>())
            .Returns(_account);
        var queue = SupportQueue.Create(QueueCode.Create("general"), "General", null);
        queue.MakeDefault();
        _setup.ListQueuesAsync(Arg.Any<CancellationToken>())
            .Returns([queue]);
        _messages.SendAsync(
                Arg.Any<Guid>(),
                Arg.Any<Guid>(),
                Arg.Any<SenderType>(),
                Arg.Any<MessageDraft>(),
                Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var conversationId = call.ArgAt<Guid>(0);
                var message = Message.Create(
                    conversationId,
                    1,
                    call.ArgAt<Guid>(1),
                    SenderType.Guest,
                    call.ArgAt<MessageDraft>(3));
                var conversation = Conversation.CreateSupport(
                    call.ArgAt<Guid>(1),
                    call.ArgAt<Guid>(1),
                    ParticipantKind.Guest,
                    queue.Id,
                    null);

                return new SentMessage(message, conversation, true);
            });
    }

    private ReceiveChannelMessageHandler Handler()
        => new(
            _accounts,
            _contactReader,
            _contactWriter,
            _setup,
            _conversationReader,
            _conversationWriter,
            _messages,
            _notifier,
            _outbox,
            _channels,
            NullLogger<ReceiveChannelMessageHandler>.Instance);

    [Fact]
    public async Task A_first_message_creates_the_contact_and_a_queued_conversation()
    {
        var result = await Handler().Handle(_command);

        result.ShouldBeTrue();
        await _contactWriter.Received(1).AddAsync(
            Arg.Is<Contact>(x => x!.ExternalChannel == ContactChannel.Zalo
                && x.ExternalId == "u-1"
                && x.DisplayName == "Lan"),
            Arg.Any<CancellationToken>());
        await _conversationWriter.Received(1).AddAsync(
            Arg.Is<Conversation>(x => x!.Type == ConversationType.Support
                && x.Status == ConversationStatus.Queued),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_known_customer_with_an_open_conversation_continues_it()
    {
        var contact = Contact.CreateExternal(ContactChannel.Zalo, "u-1", "Lan");
        var openId = Guid.CreateVersion7();
        _contactReader.FindByExternalAsync(ContactChannel.Zalo, "u-1", Arg.Any<CancellationToken>())
            .Returns(contact);
        _conversationReader.FindOpenSupportIdAsync(contact.Id, Arg.Any<CancellationToken>())
            .Returns(openId);

        await Handler().Handle(_command);

        await _contactWriter.DidNotReceive().AddAsync(
            Arg.Any<Contact>(),
            Arg.Any<CancellationToken>());
        await _conversationWriter.DidNotReceive().AddAsync(
            Arg.Any<Conversation>(),
            Arg.Any<CancellationToken>());
        await _messages.Received(1).SendAsync(
            openId,
            contact.Id,
            SenderType.Guest,
            Arg.Is<MessageDraft>(x => x!.ClientMessageId == "m-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_message_to_an_unknown_account_is_dropped()
    {
        _accounts.FindActiveAsync(ContactChannel.Zalo, "oa-1", Arg.Any<CancellationToken>())
            .Returns((ChannelAccount?)null);

        var result = await Handler().Handle(_command);

        result.ShouldBeFalse();
        await _messages.DidNotReceiveWithAnyArgs().SendAsync(
            default,
            default,
            default,
            default!,
            default);
    }

    [Fact]
    public async Task A_new_customer_without_a_name_takes_the_name_from_the_channel_profile()
    {
        _channels.GetUserProfileAsync(_account, "u-1", Arg.Any<CancellationToken>())
            .Returns(new ChannelUserProfile("u-1", "Lan Nguyen", null));

        await Handler().Handle(_command with { SenderName = "" });

        await _contactWriter.Received(1).AddAsync(
            Arg.Is<Contact>(x => x!.DisplayName == "Lan Nguyen"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_failing_profile_lookup_does_not_stop_the_message_and_the_id_is_the_name()
    {
        _channels.GetUserProfileAsync(_account, "u-1", Arg.Any<CancellationToken>())
            .Returns<Task<ChannelUserProfile?>>(_ => throw new InvalidOperationException("Zalo down"));

        var result = await Handler().Handle(_command with { SenderName = "" });

        result.ShouldBeTrue();
        await _contactWriter.Received(1).AddAsync(
            Arg.Is<Contact>(x => x!.DisplayName == "u-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_name_sent_with_the_message_needs_no_lookup()
    {
        await Handler().Handle(_command);

        await _channels.DidNotReceiveWithAnyArgs().GetUserProfileAsync(default!, default!, default);
    }
}
