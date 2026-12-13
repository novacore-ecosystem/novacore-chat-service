namespace NovaCore.Chat.Infrastructure.Messaging.Configuration;

public sealed class MessagingSourceSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Messaging:Sources";

    /// <summary>Topic prefix of the tenant service.</summary>
    public string Tenancy { get; set; } = "tenancy-service";
}
