namespace NovaCore.Chat.API.Security;

public static class AuthSchemes
{
    /// <summary>Scheme that picks the user or guest scheme by the token.</summary>
    public const string Any = "Any";
    /// <summary>Tokens of signed-in users.</summary>
    public const string User = "Bearer";
    /// <summary>Tokens of guests.</summary>
    public const string Guest = "Guest";
    /// <summary>Claim that marks a guest token.</summary>
    public const string GuestClaim = "guest";
}
