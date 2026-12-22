using MongoDB.Driver;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.BuildingBlock.Messaging.Inbox;
using NovaCore.BuildingBlock.Messaging.Inbox.Configuration;
using NovaCore.BuildingBlock.Messaging.Kafka;
using NovaCore.BuildingBlock.Messaging.Kafka.Configuration;
using NovaCore.BuildingBlock.Messaging.Mongo;
using NovaCore.BuildingBlock.Messaging.Mongo.Configuration;
using NovaCore.BuildingBlock.Messaging.Outbox;
using NovaCore.BuildingBlock.Messaging.Outbox.Configuration;
using NovaCore.BuildingBlock.Persistence.Ef.AuditOutbox;
using NovaCore.Chat.Infrastructure.Messaging.Configuration;
using NovaCore.Chat.Infrastructure.Messaging.Consumers;

namespace NovaCore.Chat.Infrastructure.Messaging;

public static class MessagingExtensions
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Registers the event consumers and the inbox that retries them
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MessagingSourceSettings>(
            configuration.GetSection(MessagingSourceSettings.Section));
        services.AddSingleton<IIntegrationEventConsumer, TenancyEventConsumer>();

        services.AddEventOutbox(configuration);
        services.AddAuditOutbox();
        services.AddMongoInbox(new MongoInboxOptions
        {
            Database = GetDatabase(configuration),
        });
        services.AddInbox(ToInboxOptions(configuration));

        return services;
    }

    /// <summary>
    /// Registers Kafka and the Mongo-backed outbox that feeds it
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddEventOutbox(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var kafka = configuration
            .GetSection("Kafka")
            .Get<KafkaOptions>() ?? new();
        var outbox = configuration
            .GetSection("Outbox")
            .Get<OutboxOptions>() ?? new();
        outbox.TopicPrefix = ServiceNames.Self;

        services.AddKafkaMessaging(ServiceNames.Self, kafka);
        services.AddMongoOutbox(new MongoOutboxOptions
        {
            Database = GetDatabase(configuration),
        });
        services.AddOutbox(outbox);

        return services;
    }

    /// <summary>
    /// Opens the Mongo database of the message stores
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>The database</returns>
    private static IMongoDatabase GetDatabase(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");

        return new MongoClient(connectionString).GetDatabase(
            configuration["Mongo:Database"] ?? _defaultDatabase);
    }

    /// <summary>
    /// Builds inbox options whose retries double from two seconds up to five minutes
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>Options, overridden by the Inbox section</returns>
    private static InboxOptions ToInboxOptions(IConfiguration configuration)
    {
        var options = new InboxOptions
        {
            PollingInterval = TimeSpan.FromSeconds(2),
            MaxRetryCount = 7,
            InitialRetryDelay = TimeSpan.FromSeconds(1),
            MaximumRetryDelay = TimeSpan.FromMinutes(2),
        };
        configuration.GetSection("Inbox").Bind(options);

        return options;
    }
}
