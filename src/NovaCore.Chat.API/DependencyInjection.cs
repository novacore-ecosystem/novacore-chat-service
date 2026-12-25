using System.Text.Json.Serialization;

using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.MultiTenancy.Web.Contributors;
using NovaCore.BuildingBlock.Web.Audit;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.BuildingBlock.Web.DeadLetters;
using NovaCore.BuildingBlock.Web.DeadLetters.Configuration;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.BuildingBlock.Web.Swagger.Configuration;
using NovaCore.Chat.API.Security;
using NovaCore.Chat.API.Tenancy;
using NovaCore.Chat.Infrastructure;

namespace NovaCore.Chat.API;

public static class DependencyInjection
{
    /// <summary>CORS policy of browser callers</summary>
    internal const string CorsPolicy = "browser";

    internal static readonly SwaggerDocOptions SwaggerOptions = new()
    {
        ServiceTitle = "NovaCore Chat Service",
        ServiceDescription = "Direct, group and customer support chat API",
        RoutePrefix = "/api/chat",
        ContactUrl = "http://localhost:5100",
        UiTitle = "Chat Service",
        IncludeJwtBearerAuth = true,
    };

    /// <summary>
    /// Registers the HTTP surface
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddExceptionHandling()
            .AddCurrentUser()
            .AddBuildingBlockAuthorization()
            .AddTokenAuthentication(configuration)
            .AddRateLimits(configuration)
            .AddTenantResolution()
            .AddTenantContributors()
            .AddSwaggerDocumentation(SwaggerOptions)
            .AddHttpAuditMetadataProvider(ServiceNames.Self)
            .AddCors(configuration)
            .ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(
                new JsonStringEnumConverter(allowIntegerValues: false)))
            .AddCarter(
                new DependencyContextAssemblyCatalog(
                    typeof(DependencyInjection).Assembly))
            .AddHealthCheckServices()
            .AddDeadLetters();

        return services;
    }

    /// <summary>
    /// Reads the browser origins
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>A collection of origins</returns>
    internal static string[] GetAllowedOrigins(IConfiguration configuration)
        => configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

    /// <summary>
    /// Adds the ways this service finds the tenant besides the shared ones
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddTenantContributors(this IServiceCollection services)
    {
        services.AddSingleton<ITenantResolveContributor, WebhookTenantContributor>();

        return services;
    }

    /// <summary>
    /// Allows the configured browser origins; none means no cross-origin access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetAllowedOrigins(configuration);

        return origins.Length == 0
            ? services.AddCors()
            : services.AddCorsPolicy(CorsPolicy, origins);
    }

    /// <summary>
    /// Exposes events that kept failing, to read them and run them again
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDeadLetters(
        this IServiceCollection services)
    {
        var read = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                ChatPermissions.DeadLetter.View),
        };
        var retry = new DeadLetterEndpoint
        {
            Protect = builder => builder.RequirePermissions(
                ChatPermissions.DeadLetter.Manage),
        };
        var options = new DeadLetterEndpointOptions
        {
            Search = read,
            Count = read,
            Get = read,
            Retry = retry,
            RetryMany = retry,
            RetryAll = retry,
        };
        services.AddDeadLetterEndpoints(options);

        return services;
    }
}
