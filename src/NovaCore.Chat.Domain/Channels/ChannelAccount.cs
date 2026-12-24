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
            IsActive = true,
        };
        account.Update(
            name,
            appId,
            secretKey,
            accessToken,
            queueId);

        return account;
    }

    /// <summary>
    /// Changes the labels, credentials and routing
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="appId">Application id</param>
    /// <param name="secretKey">Secret that signs events</param>
    /// <param name="accessToken">Token to send messages</param>
    /// <param name="queueId">Queue for new conversations</param>
    public void Update(
        string name,
        string appId,
        string secretKey,
        string accessToken,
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
        SecretKey = Guard.Required(
            secretKey,
            MaxValueLength,
            "Secret key");
        AccessToken = Guard.Required(
            accessToken,
            MaxValueLength,
            "Access token");
        QueueId = queueId;
    }

    /// <summary>
    /// Starts or stops accepting events
    /// </summary>
    /// <param name="isActive">Is active</param>
    public void SetActive(bool isActive) => IsActive = isActive;
}
