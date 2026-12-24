using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.Chat.Application.Common;
using NovaCore.Chat.Infrastructure.ExternalApis.Channels;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo;
using NovaCore.Chat.Infrastructure.Jobs;
using NovaCore.Chat.Infrastructure.Messaging;
using NovaCore.Chat.Infrastructure.Realtime;
using NovaCore.Chat.Infrastructure.Security;

namespace NovaCore.Chat.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers live connections, events and scheduled work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAppLogger()
            .AddChatPolicy(configuration)
            .AddSecretProtection(configuration)
            .AddChannels()
            .AddRealtime(configuration)
            .AddMessaging(configuration)
            .AddChatJobs(configuration);

        return services;
    }

    /// <summary>
    /// Registers the checks of events from messaging platforms
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddChannels(this IServiceCollection services)
    {
        services.AddZalo(new ZaloOptions());
        services.AddChannelMessaging();

        return services;
    }

    /// <summary>
    /// Reads the limits of the chat rules
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddChatPolicy(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var policy = configuration
            .GetSection("Chat")
            .Get<ChatPolicy>() ?? new();
        if (policy.RecallWindow <= TimeSpan.Zero || policy.TransferLifetime <= TimeSpan.Zero)
            throw new InvalidOperationException("Chat:RecallWindow and Chat:TransferLifetime must be positive.");

        services.AddSingleton(policy);

        return services;
    }
}
