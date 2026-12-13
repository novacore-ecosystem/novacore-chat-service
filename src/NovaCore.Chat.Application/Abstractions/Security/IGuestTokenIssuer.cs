namespace NovaCore.Chat.Application.Abstractions.Security;

public interface IGuestTokenIssuer
{
    /// <summary>
    /// Signs a token that lets a guest use chat only.
    /// </summary>
    /// <param name="contactId">Contact of the guest</param>
    /// <param name="displayName">Name</param>
    /// <returns>The token and when it ends</returns>
    GuestToken Issue(
        Guid contactId,
        string displayName);
}
