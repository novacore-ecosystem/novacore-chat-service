using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Chat.Application.Common.Queues;
using NovaCore.Chat.DbMigrator.Hosting;
using NovaCore.Chat.Infrastructure.Tenancy;
using NovaCore.Chat.Persistence.Engine;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        // The host and every tenant database carry the same tables
        var tenantRunner = context.Services.GetRequiredService<ITenantRunner>();
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                async (scope, token) =>
                {
                    await scope
                        .GetRequiredService<ChatDbContext>()
                        .Database
                        .MigrateAsync(token);

                    var queueProvisioner = scope.GetRequiredService<ISupportQueueProvisioner>();
                    await queueProvisioner.EnsureDefaultAsync(token);
                },
                ct);
        }
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Chat.DbMigrator starting (environment: {Environment})",
    environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("Chat.DbMigrator failed");
    return 1;
}

logger.LogInformation("Chat.DbMigrator completed");
return 0;
