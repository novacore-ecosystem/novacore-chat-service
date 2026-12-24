using NovaCore.Chat.Application.Abstractions.Channels;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Channels;

public static class ChannelMessagingExtensions
{
    /// <summary>
    /// Registers the service that serves many channels
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddChannelMessaging(this IServiceCollection services)
    {
        services.AddScoped<ChannelMessengerResolver>();
        services.AddScoped<IChannelMessageService, ChannelMessageService>();

        return services;
    }
}
