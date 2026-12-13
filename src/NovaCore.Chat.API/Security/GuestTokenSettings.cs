namespace NovaCore.Chat.API.Security;

public sealed class GuestTokenSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "GuestToken";

    /// <summary>Key guest tokens are signed with; never the user token key.</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Who issues guest tokens.</summary>
    public string Issuer { get; set; } = string.Empty;
    /// <summary>Who guest tokens are for.</summary>
    public string Audience { get; set; } = string.Empty;
    /// <summary>How long a guest token lasts.</summary>
    public TimeSpan Lifetime { get; set; } = TimeSpan.FromDays(7);
}
