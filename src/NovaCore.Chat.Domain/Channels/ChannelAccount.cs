using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.Domain.Channels;

/// <summary>
/// Connection of a tenant to an external messaging account
/// </summary>
/// <remarks>
/// Customers who write to the account arrive as contacts of the same channel
/// </remarks>
public sealed class ChannelAccount : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest identifier or secret</summary>
    public const int MaxValueLength = 500;
    /// <summary>Longest stored secret or token; protected values are longer than the text they hide</summary>
    public const int MaxSecretLength = 1500;

    /// <summary>Messaging platform</summary>
    public ContactChannel Channel { get; private set; }
    /// <summary>Id of the account on the platform</summary>
    public string ExternalId { get; private set; } = string.Empty;
    /// <summary>Name shown to staff</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Application id on the platform</summary>
    public string AppId { get; private set; } = string.Empty;
    /// <summary>Secret that signs incoming events</summary>
    public string SecretKey { get; private set; } = string.Empty;
    /// <summary>Token used to send messages</summary>
    public string AccessToken { get; private set; } = string.Empty;
    /// <summary>Token that gets a new access token; empty when the platform has none</summary>
    public string RefreshToken { get; private set; } = string.Empty;
    /// <summary>When the access token stops working; empty when unknown</summary>
    public DateTimeOffset? AccessTokenExpiresAt { get; private set; }
    /// <summary>When the tokens were last set or renewed</summary>
    public DateTimeOffset? TokensUpdatedAt { get; private set; }
    /// <summary>Whether the tokens cannot be renewed and the tenant must authorize the app again</summary>
    public bool NeedsReauthorization { get; private set; }
    /// <summary>Queue that receives new conversations; empty for the default queue</summary>
    public Guid? QueueId { get; private set; }
    /// <summary>Whether incoming events are accepted</summary>
    public bool IsActive { get; private set; }

    private ChannelAccount()
    {
    }

    /// <summary>
    /// Creates an active account
    /// </summary>
    /// <param name="channel">Messaging platform</param>
    /// <param name="externalId">Id on the platform</param>
    /// <param name="name">Name</param>
    /// <param name="appId">Application id</param>
    /// <param name="secretKey">Secret that signs events</param>
    /// <param name="accessToken">Token to send messages</param>
    /// <param name="queueId">Queue for new conversations</param>
    /// <returns>The account</returns>
    public static ChannelAccount Create(
        ContactChannel channel,
        string externalId,
        string name,
        string appId,
        string secretKey,
        string accessToken,
        Guid? queueId)
    {
        var account = new ChannelAccount
        {
            Id = Guid.CreateVersion7(),
            Channel = channel,
            ExternalId = Guard.Required(
                externalId,
                MaxValueLength,
                "Account id"),
            AccessToken = Guard.Required(
                accessToken,
                MaxSecretLength,
                "Access token"),
            IsActive = true,
        };
        account.Update(
            name,
            appId,
            secretKey,
            queueId);

        return account;
    }

    /// <summary>
    /// Changes the labels, the signing secret and the routing
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="appId">Application id</param>
    /// <param name="secretKey">Secret that signs events; blank keeps the current one</param>
    /// <param name="queueId">Queue for new conversations</param>
    public void Update(
        string name,
        string appId,
        string? secretKey,
        Guid? queueId)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        AppId = Guard.Required(
            appId,
            MaxValueLength,
            "App id");
        if (!string.IsNullOrWhiteSpace(secretKey) || SecretKey.Length == 0)
            SecretKey = Guard.Required(
                secretKey,
                MaxSecretLength,
                "Secret key");

        QueueId = queueId;
    }

    /// <summary>
    /// Starts or stops accepting events
    /// </summary>
    /// <param name="isActive">Is active</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    #region Tokens
    // Tokens the platform issues to send messages, with their expiry and renewal state

    /// <summary>
    /// Replaces the tokens and clears the need to authorize again
    /// </summary>
    /// <param name="accessToken">Token to send messages</param>
    /// <param name="refreshToken">Token that renews the access token; blank when the platform has none</param>
    /// <param name="expiresAt">When the access token stops working</param>
    /// <param name="now">Current time</param>
    public void SetTokens(
        string accessToken,
        string? refreshToken,
        DateTimeOffset? expiresAt,
        DateTimeOffset now)
    {
        AccessToken = Guard.Required(
            accessToken,
            MaxSecretLength,
            "Access token");
        RefreshToken = Guard.Optional(
            refreshToken,
            MaxSecretLength,
            "Refresh token");
        AccessTokenExpiresAt = expiresAt;
        TokensUpdatedAt = now;
        NeedsReauthorization = false;
    }

    /// <summary>
    /// Marks the tokens as unusable until the tenant authorizes the app again
    /// </summary>
    public void RequireReauthorization() => NeedsReauthorization = true;

    /// <summary>
    /// Tells whether the access token should be renewed now
    /// </summary>
    /// <param name="now">Current time</param>
    /// <param name="margin">How long before expiry to renew</param>
    /// <returns>True when a refresh token exists and the access token is expired or about to expire</returns>
    public bool IsDueForRenewal(
        DateTimeOffset now,
        TimeSpan margin)
    {
        var canRenew = RefreshToken.Length > 0 && !NeedsReauthorization;
        var isExpiring = AccessTokenExpiresAt is null || AccessTokenExpiresAt - now <= margin;

        return canRenew && isExpiring;
    }
    #endregion
}
