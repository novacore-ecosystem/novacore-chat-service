namespace NovaCore.Chat.Application.Abstractions.Security;

public interface IChatActor
{
    /// <summary>User id, or the contact id of a guest</summary>
    Guid Id { get; }
    /// <summary>Whether the caller is a user or a guest</summary>
    ParticipantKind Kind { get; }
    /// <summary>Display name from the token, or a generic label</summary>
    string Name { get; }

    /// <summary>
    /// Whether the caller holds a permission
    /// </summary>
    /// <param name="permission">Permission key</param>
    /// <returns>True when granted</returns>
    bool Has(string permission);
}
