namespace NovaCore.Chat.Domain.Conversations.Permissions;

public enum GroupAction : byte
{
    /// <summary>Change the title, description or picture.</summary>
    EditDetails = 1,
    /// <summary>Invite people.</summary>
    AddMember = 2,
    /// <summary>Take a member out.</summary>
    RemoveMember = 3,
    /// <summary>Pin and unpin messages.</summary>
    PinMessage = 4,
    /// <summary>Appoint or dismiss deputies.</summary>
    ManageDeputies = 5,
    /// <summary>Hand the group to someone else.</summary>
    TransferOwnership = 6,
    /// <summary>Close the group for everyone.</summary>
    Dissolve = 7,
}
