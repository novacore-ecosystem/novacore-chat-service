using Microsoft.IdentityModel.JsonWebTokens;

namespace NovaCore.Chat.API.Security;

/// <summary>
/// Reads the token of a request and names the scheme that has to validate it
/// </summary>
/// <remarks>
/// The audience is read unverified only to choose; the chosen scheme validates the whole token.
/// </remarks>
internal static class TokenSelector
{
    private const string BearerPrefix = "Bearer ";

    /// <summary>
    /// Reads the token from the header, or from the query on the live connection
    /// </summary>
    /// <param name="request">Request</param>
    /// <param name="hubPath">Route of the live connection</param>
    /// <returns>The token, or null</returns>
    internal static string? ReadToken(
        HttpRequest request,
        string hubPath)
    {
        var header = request.Headers.Authorization.ToString();
        if (header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
            return header[BearerPrefix.Length..].Trim();

        // Browsers cannot set headers on WebSocket connections
        return request.Path.StartsWithSegments(hubPath)
            ? request.Query["access_token"].ToString()
            : null;
    }

    /// <summary>
    /// Names the scheme for a token
    /// </summary>
    /// <param name="token">Token, when the request carries one</param>
    /// <param name="guestAudience">Audience of guest tokens</param>
    /// <returns>Scheme name</returns>
    internal static string SelectScheme(
        string? token,
        string guestAudience)
    {
        return IsGuestToken(token, guestAudience)
            ? AuthSchemes.Guest
            : AuthSchemes.User;
    }

    /// <summary>
    /// Whether a token claims the guest audience
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="guestAudience">Guest audience</param>
    /// <returns>True for a guest token</returns>
    private static bool IsGuestToken(
        string? token,
        string guestAudience)
    {
        var handler = new JsonWebTokenHandler();
        if (string.IsNullOrWhiteSpace(token) || !handler.CanReadToken(token)) return false;

        try
        {
            return handler
                .ReadJsonWebToken(token)
                .Audiences
                .Contains(guestAudience);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
