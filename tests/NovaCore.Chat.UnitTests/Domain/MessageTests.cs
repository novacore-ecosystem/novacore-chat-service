using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Chat.Domain.Messages;
using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.UnitTests.Domain;

public class MessageTests
{
    private static readonly TimeSpan _window = TimeSpan.FromHours(24);
    private readonly Guid _sender = Guid.CreateVersion7();

    [Fact]
    public void A_message_needs_text_or_an_attachment()
        => Should.Throw<InvalidArgumentException>(() => Create(string.Empty));

    [Fact]
    public void The_sender_recalls_in_time_and_the_text_is_kept()
    {
        var message = Create("hello");

        message.Recall(
            _sender,
            message.CreatedAt.AddHours(1),
            _window);

        message.Status.ShouldBe(MessageStatus.Recalled);
        message.Content.ShouldBe("hello");
    }

    [Fact]
    public void Someone_else_cannot_recall()
    {
        var message = Create("hello");

        Should.Throw<InvalidStateException>(() => message.Recall(
            Guid.CreateVersion7(),
            message.CreatedAt,
            _window));
    }

    [Fact]
    public void An_old_message_cannot_be_recalled()
    {
        var message = Create("hello");

        Should.Throw<InvalidStateException>(() => message.Recall(
            _sender,
            message.CreatedAt.AddHours(25),
            _window));
    }

    [Fact]
    public void A_person_has_one_reaction()
    {
        var message = Create("hello");
        var person = Guid.CreateVersion7();

        message.React(person, ReactionType.Like);
        message.React(person, ReactionType.Love);

        message.Reactions
            .ShouldHaveSingleItem()
            .Type
            .ShouldBe(ReactionType.Love);
    }

    private Message Create(string content)
    {
        var draft = new MessageDraft(
            "client-1",
            MessageType.Text,
            content);

        return Message.Create(
            Guid.CreateVersion7(),
            sequence: 1,
            _sender,
            SenderType.User,
            draft);
    }
}
