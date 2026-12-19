using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Chat.Application.Abstractions.Security;
using NovaCore.Chat.Application.Common;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.UnitTests.Application;

public class ConversationAccessTests
{
    private readonly Guid _guest = Guid.CreateVersion7();

    [Fact]
    public void Outsiders_are_told_the_conversation_does_not_exist()
    {
        var actor = CreateActor(ParticipantKind.User);

        Should.Throw<NotFoundException>(() => ConversationAccess.EnsureCanRead(
            CreateSupport(),
            actor));
    }

    [Fact]
    public void Support_staff_read_support_conversations()
    {
        var actor = CreateActor(
            ParticipantKind.User,
            ChatPermissions.Support.View);

        Should.NotThrow(() => ConversationAccess.EnsureCanRead(
            CreateSupport(),
            actor));
    }

    [Fact]
    public void Support_staff_do_not_read_direct_conversations()
    {
        var actor = CreateActor(
            ParticipantKind.User,
            ChatPermissions.Support.View);
        var direct = Conversation.CreateDirect(
            Guid.CreateVersion7(),
            Guid.CreateVersion7());

        Should.Throw<NotFoundException>(() => ConversationAccess.EnsureCanRead(
            direct,
            actor));
    }

    [Fact]
    public void Only_the_assignee_passes_the_assignee_check()
    {
        var conversation = CreateSupport();
        var assignee = CreateActor(ParticipantKind.User);
        conversation.Accept(assignee.Id);

        Should.NotThrow(() => ConversationAccess.EnsureAssignee(
            conversation,
            assignee));
        Should.Throw<ForbiddenException>(() => ConversationAccess.EnsureAssignee(
            conversation,
            CreateActor(ParticipantKind.User)));
    }

    private Conversation CreateSupport()
        => Conversation.CreateSupport(
            _guest,
            _guest,
            ParticipantKind.Guest,
            Guid.CreateVersion7(),
            reason: null);

    private static IChatActor CreateActor(
        ParticipantKind kind,
        params string[] permissions)
    {
        var actor = Substitute.For<IChatActor>();
        var id = Guid.CreateVersion7();
        actor.Id.Returns(id);
        actor.Kind.Returns(kind);
        actor
            .Has(Arg.Any<string>())
            .Returns(x => permissions.Contains(x.Arg<string>()));

        return actor;
    }
}
