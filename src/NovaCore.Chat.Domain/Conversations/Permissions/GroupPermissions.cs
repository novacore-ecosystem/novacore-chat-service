using NovaCore.Chat.Domain.Conversations.Enums;

namespace NovaCore.Chat.Domain.Conversations.Permissions;

/// <summary>
/// What each fixed role may do in a group.
/// </summary>
public static class GroupPermissions
{
    private static readonly HashSet<GroupAction> _deputyActions =
    [
        GroupAction.EditDetails,
        GroupAction.AddMember,
        GroupAction.RemoveMember,
        GroupAction.PinMessage,
    ];

    /// <summary>
    /// Whether a role may do an action.
    /// </summary>
    /// <param name="role">Role</param>
    /// <param name="action">Action</param>
    /// <returns>True when allowed</returns>
    public static bool Allows(
        ParticipantRole role,
        GroupAction action)
        => role switch
        {
            ParticipantRole.Owner => true,
            ParticipantRole.Deputy => _deputyActions.Contains(action),
            _ => false,
        };
}
