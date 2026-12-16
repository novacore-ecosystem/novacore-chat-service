using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application;
using NovaCore.Chat.Application.Common;

namespace NovaCore.Chat.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<NoticePublisher>();
        services.AddApplicationBehaviors();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
