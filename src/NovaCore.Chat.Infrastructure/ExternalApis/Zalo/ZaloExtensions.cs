using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Interceptors;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Tokens;

using Refit;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

public static class ZaloExtensions
{
    /// <summary>
    /// Registers the Zalo APIs, their handlers, the token provider and the adapter
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="options">Settings of the Zalo module</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddZalo(
        this IServiceCollection services,
        ZaloOptions options)
    {
        services.AddSingleton(options);
        services.AddTransient<ZaloRateLimitHandler>();
        services.AddTransient<ZaloRawLogHandler>();

        // Handlers run outside in: rate limit retries, each attempt is logged
        services
            .AddRefitClient<IZaloOaApiV3>()
            .ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(options.ApiUrl);
                client.Timeout = options.Timeout;
            })
            .AddHttpMessageHandler<ZaloRateLimitHandler>()
            .AddHttpMessageHandler<ZaloRawLogHandler>();

        services
            .AddRefitClient<IZaloOAuthApi>()
            .ConfigureHttpClient(client =>
            {
                client.BaseAddress = new Uri(options.OAuthUrl);
                client.Timeout = options.Timeout;
            })
            .AddHttpMessageHandler<ZaloRawLogHandler>();

        services.AddScoped<ZaloTokenProvider>();
        services.AddScoped<ZaloService>();
        services.AddScoped<IZaloService>(provider => provider.GetRequiredService<ZaloService>());
        services.AddScoped<IChannelMessenger>(provider => provider.GetRequiredService<ZaloService>());

        return services;
    }
}
