using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.Chat.Persistence.Engine;
using NovaCore.Chat.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Chat.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access; the multi-tenancy services must be registered first
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
    {
        return builder.AddNpgsql();
    }

    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<ChatDbContext>(options);

        return services;
    }

    /// <summary>
    /// Registers repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScopedByInterface(
            typeof(IRepository<>),
            typeof(ChatDbContext));

        return services;
    }

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScopedByInterface(
            typeof(IPersistenceService),
            typeof(ChatDbContext));

        return services;
    }

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, ChatUnitOfWork>();

        return services;
    }

    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAuditHierarchy(
        this IServiceCollection services)
    {
        services.ConfigureAuditHierarchy(builder =>
        {
            builder.Entity<Conversation>().IsRoot(x => x.Id);
            builder
                .Entity<ConversationParticipant>()
                .BelongsTo<Conversation>(x => x.ConversationId);
            builder
                .Entity<ConversationTransfer>()
                .BelongsTo<Conversation>(x => x.ConversationId);
            builder
                .Entity<ConversationNote>()
                .BelongsTo<Conversation>(x => x.ConversationId);
            builder
                .Entity<ConversationRating>()
                .BelongsTo<Conversation>(x => x.ConversationId);
            builder.Entity<Contact>().IsRoot(x => x.Id);
            builder.Entity<SupportQueue>().IsRoot(x => x.Id);
            builder.Entity<Tag>().IsRoot(x => x.Id);
            builder.Entity<ReasonSuggestion>().IsRoot(x => x.Id);
            builder
                .Entity<ReasonSuggestionText>()
                .BelongsTo<ReasonSuggestion>(x => x.ReasonSuggestionId);
        });

        return services;
    }
}
