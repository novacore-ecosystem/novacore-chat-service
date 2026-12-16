using System.Threading.RateLimiting;

using Microsoft.AspNetCore.RateLimiting;

namespace NovaCore.Chat.API.Security;

internal static class RateLimits
{
    /// <summary>Policy of anonymous guest session creation</summary>
    internal const string GuestSession = "guest-session";

    /// <summary>
    /// Limits how often one address may act without signing in
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddRateLimits(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var perMinute = configuration.GetValue(
            "RateLimits:GuestSessionPerMinute",
            10);
        if (perMinute <= 0)
            throw new InvalidOperationException("RateLimits:GuestSessionPerMinute must be positive.");

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(
                GuestSession,
                context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = perMinute,
                        Window = TimeSpan.FromMinutes(1),
                    }));
        });

        return services;
    }
}
