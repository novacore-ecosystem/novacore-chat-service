namespace NovaCore.Chat.Application.Abstractions.Security;

public interface IGuestTokenReader
{
    /// <summary>
    /// Checks a guest token and reads the contact it belongs to
    /// </summary>
    /// <param name="accessToken">Guest access token</param>
    /// <returns>Contact id, or null when the token is not valid for this tenant</returns>
    Task<Guid?> ReadContactIdAsync(
        string accessToken,
        CancellationToken ct = default);
}
