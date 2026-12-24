using NovaCore.Chat.Application.Abstractions.Persistence.Contacts;
using NovaCore.Chat.Application.Abstractions.Persistence.Conversations;
using NovaCore.Chat.Application.Abstractions.Persistence.Messages;
using NovaCore.Chat.Application.Abstractions.Realtime;
using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;
using NovaCore.Chat.Domain.Messages;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.UnitTests.Application.Channels;

public class ReceiveChannelReceiptTests
{
    private readonly IContactReadService _contacts = Substitute.For<IContactReadService>();
    private readonly IMessageReadService _messages = Substitute.For<IMessageReadService>();
    private readonly IConversationReadService _conversationReader = Substitute.For<IConversationReadService>();
    private readonly IConversationWriteService _conversationWriter = Substitute.For<IConversationWriteService>();
    private readonly IChatNotifier _notifier = Substitute.For<IChatNotifier>();
    private readonly Contact _contact = Contact.CreateExternal(ContactChannel.Zalo, "u-1", "Lan");
    private readonly Conversation _conversation;

    public ReceiveChannelReceiptTests()
    {
        _conversation = Conversation.CreateSupport(
            _contact.Id,
            _contact.Id,
            ParticipantKind.Guest,
            Guid.CreateVersion7(),
            null);
        _contacts.FindByExternalAsync(ContactChannel.Zalo, "u-1", Arg.Any<CancellationToken>())
            .Returns(_contact);
        _conversationReader.FindAsync(_conversation.Id, Arg.Any<CancellationToken>())
            .Returns(_conversation);
        _conversationWriter.MarkReadAsync(_conversation.Id, _contact.Id, Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(_conversation);
        _conversationWriter.MarkDeliveredAsync(_conversation.Id, _contact.Id, Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(_conversation);
    }

    private ReceiveChannelReceiptHandler Handler() => new(
        _contacts,
        _messages,
        _conversationReader,
        _conversationWriter,
        _notifier);

    private Message Reply(long sequence, string externalId)
    {
        var message = Message.Create(
            _conversation.Id,
            sequence,
            Guid.CreateVersion7(),
            SenderType.User,
            new MessageDraft($"c-{sequence}", MessageType.Text, "Chao"));
        message.LinkExternalMessage(externalId);

        return message;
    }

    [Fact]
    public async Task A_read_moves_the_mark_to_the_newest_message_named()
    {
        _messages.ListByExternalIdsAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns([Reply(2, "m-1"), Reply(5, "m-2")]);

        await Handler().Handle(new ReceiveChannelReceiptCommand(
            ContactChannel.Zalo,
            "u-1",
            ["m-1", "m-2"],
            ChannelReceiptKind.Read));

        await _conversationWriter.Received(1).MarkReadAsync(
            _conversation.Id,
            _contact.Id,
            5,
            Arg.Any<CancellationToken>());
        await _notifier.ReceivedWithAnyArgs(1).NotifyAsync(default!, default!, default!, default);
    }

    [Fact]
    public async Task A_delivery_moves_the_delivered_mark()
    {
        _messages.ListByExternalIdsAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns([Reply(2, "m-1")]);

        await Handler().Handle(new ReceiveChannelReceiptCommand(
            ContactChannel.Zalo,
            "u-1",
            ["m-1"],
            ChannelReceiptKind.Delivered));

        await _conversationWriter.Received(1).MarkDeliveredAsync(
            _conversation.Id,
            _contact.Id,
            2,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Messages_NovaCore_does_not_know_change_nothing()
    {
        _messages.ListByExternalIdsAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns([]);

        await Handler().Handle(new ReceiveChannelReceiptCommand(
            ContactChannel.Zalo,
            "u-1",
            ["typed-in-zalo"],
            ChannelReceiptKind.Read));

        await _conversationWriter.DidNotReceiveWithAnyArgs().MarkReadAsync(default, default, default, default);
    }

    [Fact]
    public async Task An_unknown_customer_changes_nothing()
    {
        _contacts.FindByExternalAsync(ContactChannel.Zalo, "u-1", Arg.Any<CancellationToken>())
            .Returns((Contact?)null);

        await Handler().Handle(new ReceiveChannelReceiptCommand(
            ContactChannel.Zalo,
            "u-1",
            ["m-1"],
            ChannelReceiptKind.Read));

        await _messages.DidNotReceiveWithAnyArgs().ListByExternalIdsAsync(default!, default);
    }
}
