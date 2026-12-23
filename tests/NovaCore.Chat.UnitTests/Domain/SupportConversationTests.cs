using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.UnitTests.Domain;

public class SupportConversationTests
{
    private static readonly TimeSpan _lifetime = TimeSpan.FromMinutes(5);
    private readonly Guid _guest = Guid.CreateVersion7();
    private readonly Guid _first = Guid.CreateVersion7();
    private readonly Guid _second = Guid.CreateVersion7();
    private readonly DateTime _now = DateTime.UtcNow;

    [Fact]
    public void A_waiting_conversation_is_accepted_once()
    {
        var conversation = CreateSupport();

        conversation.Accept(_first);

        conversation.AssigneeId.ShouldBe(_first);
        Should.Throw<InvalidStatusException>(() => conversation.Accept(_second));
    }

    [Fact]
    public void A_bot_note_keeps_its_label_and_has_no_author_id()
    {
        var conversation = CreateAccepted();

        var note = conversation.AddNote(
            null,
            "CHATBOT",
            "[2026/12/24 10:00] CHATBOT: stock is 15",
            false);

        note.AuthorId.ShouldBeNull();
        note.AuthorName.ShouldBe("CHATBOT");
        conversation.Type.ShouldBe(ConversationType.Support);
    }

    [Fact]
    public void An_invitation_does_not_move_ownership()
    {
        var conversation = CreateAccepted();

        Request(conversation);

        conversation.AssigneeId.ShouldBe(_first);
    }

    [Fact]
    public void Accepting_an_invitation_moves_ownership_and_records_it()
    {
        var conversation = CreateAccepted();
        var transfer = Request(conversation);

        conversation.AcceptTransfer(
            transfer.Id,
            _second,
            _now);

        conversation.AssigneeId.ShouldBe(_second);
        conversation.FindActive(_first).ShouldBeNull();
        var record = conversation.Assignments.Last();
        record.PreviousAssigneeId.ShouldBe(_first);
        record.NewAssigneeId.ShouldBe(_second);
        record.Outcome.ShouldBe(AssignmentOutcome.Accepted);
    }

    [Fact]
    public void Only_one_invitation_waits_at_a_time()
    {
        var conversation = CreateAccepted();
        Request(conversation);

        Should.Throw<InvalidStateException>(() => Request(conversation));
    }

    [Fact]
    public void A_late_answer_is_refused_and_the_invitation_expires()
    {
        var conversation = CreateAccepted();
        var transfer = Request(conversation);
        var late = _now.Add(_lifetime);

        Should.Throw<InvalidStatusException>(() => conversation.AcceptTransfer(
            transfer.Id,
            _second,
            late));

        conversation.ExpireTransfers(late).ShouldBe(1);
        transfer.Status.ShouldBe(TransferStatus.Expired);
        conversation.Assignments
            .Last()
            .Outcome
            .ShouldBe(AssignmentOutcome.Expired);
    }

    [Fact]
    public void Only_the_assignee_marks_it_done_and_it_stays_closed()
    {
        var conversation = CreateAccepted();
        var transfer = Request(conversation);

        Should.Throw<InvalidStateException>(() => conversation.Complete(
            _second,
            _now));
        conversation.Complete(_first, _now);

        conversation.Status.ShouldBe(ConversationStatus.Closed);
        transfer.Status.ShouldBe(TransferStatus.Cancelled);
        Should.Throw<InvalidStatusException>(conversation.EnsureNotClosed);
    }

    [Fact]
    public void Only_a_finished_conversation_is_rated_once()
    {
        var conversation = CreateAccepted();
        Should.Throw<InvalidStatusException>(() => conversation.Rate(5, null));
        conversation.Complete(_first, _now);

        conversation.Rate(5, "Good");

        Should.Throw<BusinessRuleException>(() => conversation.Rate(4, null));
    }

    private Conversation CreateSupport()
        => Conversation.CreateSupport(
            Guid.CreateVersion7(),
            _guest,
            ParticipantKind.Guest,
            Guid.CreateVersion7(),
            "Order");

    private Conversation CreateAccepted()
    {
        var conversation = CreateSupport();
        conversation.Accept(_first);

        return conversation;
    }

    private ConversationTransfer Request(Conversation conversation)
        => conversation.RequestTransfer(
            _first,
            _second,
            reason: null,
            _now,
            _lifetime);
}
