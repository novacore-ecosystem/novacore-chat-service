using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Chat.Domain.Conversations;
using NovaCore.Chat.Domain.Conversations.Enums;
using NovaCore.Chat.Domain.Conversations.Permissions;

namespace NovaCore.Chat.UnitTests.Domain;

public class GroupConversationTests
{
    private readonly Guid _owner = Guid.CreateVersion7();
    private readonly Guid _member = Guid.CreateVersion7();

    [Fact]
    public void The_creator_owns_the_group()
    {
        var group = CreateGroup();

        group.FindActive(_owner)!.Role.ShouldBe(ParticipantRole.Owner);
        group.FindActive(_member)!.Role.ShouldBe(ParticipantRole.Member);
    }

    [Fact]
    public void The_owner_cannot_leave_others_behind()
    {
        var group = CreateGroup();

        Should.Throw<InvalidStateException>(() => group.Leave(_owner));
    }

    [Fact]
    public void Ownership_moves_to_one_member()
    {
        var group = CreateGroup();

        group.TransferOwnership(_owner, _member);

        group.FindActive(_member)!.Role.ShouldBe(ParticipantRole.Owner);
        group.FindActive(_owner)!.Role.ShouldBe(ParticipantRole.Member);
    }

    [Fact]
    public void The_last_one_out_closes_the_group()
    {
        var group = CreateGroup();
        group.Leave(_member);

        group.Leave(_owner);

        group.Status.ShouldBe(ConversationStatus.Closed);
    }

    [Fact]
    public void A_removed_member_can_be_invited_again_as_member()
    {
        var group = CreateGroup();
        group.SetDeputy(_member, isDeputy: true);
        group.RemoveMember(_member);

        group.AddMember(_member);

        group.FindActive(_member)!.Role.ShouldBe(ParticipantRole.Member);
    }

    [Theory]
    [InlineData(ParticipantRole.Deputy, GroupAction.RemoveMember, true)]
    [InlineData(ParticipantRole.Deputy, GroupAction.ManageDeputies, false)]
    [InlineData(ParticipantRole.Deputy, GroupAction.Dissolve, false)]
    [InlineData(ParticipantRole.Member, GroupAction.AddMember, false)]
    [InlineData(ParticipantRole.Owner, GroupAction.TransferOwnership, true)]
    public void Each_role_has_fixed_actions(
        ParticipantRole role,
        GroupAction action,
        bool allowed)
        => GroupPermissions.Allows(role, action).ShouldBe(allowed);

    [Fact]
    public void A_direct_conversation_has_one_key_for_both_users()
        => Conversation.ToDirectKey(_owner, _member)
            .ShouldBe(Conversation.ToDirectKey(_member, _owner));

    private Conversation CreateGroup()
        => Conversation.CreateGroup(
            _owner,
            "Team",
            [_member]);
}
