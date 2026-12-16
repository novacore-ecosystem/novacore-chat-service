using Microsoft.AspNetCore.SignalR;

using NovaCore.Chat.Application.Abstractions.Realtime;

using StackExchange.Redis;

namespace NovaCore.Chat.Infrastructure.Realtime;

internal static class RealtimeExtensions
{
    /// <summary>
    /// Registers live connections, shared between instances when a Redis backplane is configured
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddRealtime(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var signalR = services.AddSignalR();
        var backplane = configuration["Redis:ConnectionString"];
        if (!string.IsNullOrWhiteSpace(backplane))
            signalR.AddStackExchangeRedis(
                backplane,
                options => options.Configuration.ChannelPrefix = RedisChannel.Literal(ServiceNames.Self));

        services.AddScoped<IChatNotifier, SignalRChatNotifier>();

        return services;
    }
}
