using System.Text.Json;

using MediatR;

using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.Chat.Application.Features.Events.Commands.ApplyTenantVersion;
using NovaCore.Chat.Infrastructure.Messaging.Configuration;
using NovaCore.Chat.Infrastructure.Tenancy;

namespace NovaCore.Chat.Infrastructure.Messaging.Consumers;

/// <summary>
/// Drops cached tenant settings when the tenant service changes them
/// </summary>
public sealed class TenancyEventConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources) : IIntegrationEventConsumer
{
    public IEnumerable<string> Topics =>
    [
        $"{sources.Value.Tenancy}.{nameof(TenantVersionChangedIntegrationEvent).ToLowerInvariant()}",
    ];

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var received = JsonSerializer.Deserialize<TenantVersionChangedIntegrationEvent>(message)
            ?? throw new InvalidOperationException("The message is not a tenant version change.");
        var command = new ApplyTenantVersionCommand(received.TenantId);

        // Runs as the host: the change is about the tenant's settings, not its data
        await tenantRunner.RunAsync(
            tenantId: null,
            (services, token) => services
                .GetRequiredService<ISender>()
                .Send(command, token),
            ct);
    }
}
