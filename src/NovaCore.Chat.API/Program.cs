using NovaCore.BuildingBlock.Infrastructure.Observability;
using NovaCore.BuildingBlock.Messaging.Kafka.Tracing;
using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.Chat.API;
using NovaCore.Chat.Application;
using NovaCore.Chat.Infrastructure;
using NovaCore.Chat.Infrastructure.Tenancy;
using NovaCore.Chat.Persistence;

using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Personal secret files are added after environment variables and the command line, so they always win; only Vault is read later
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false);

var vault = builder.Configuration
    .GetSection("Vault")
    .Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging(
        "chat-api",
        context.Configuration
            .GetSection("Logging:App")
            .Get<AppLoggingOptions>())
    // Request pipeline, EF commands and HTTP client chatter drown out the service logs
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", LogEventLevel.Warning)
    .WriteToSeq(
        context.Configuration
            .GetSection("Logging:Seq")
            .Get<SeqLoggingOptions>() ?? new()
            {
                Enabled = false,
            }));

// Tenancy comes first: the database context follows the current tenant
builder.Services
    .AddTenancy(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "chat-api",
        builder.Configuration
            .GetSection("Tracing")
            .Get<TracingOptions>() ?? new()
            {
                Enabled = false,
            },
        tracing => tracing
        .AddPersistenceTracing()
        .AddKafkaMessagingTracing()
        .AddInfrastructureTracing());

var app = builder.Build();

// Migrations and seeding run separately, before this service starts
app.UseApplication();

app.Run();
