using MediatR;

using NovaCore.BuildingBlock.BackgroundJobs.Jobs;
using NovaCore.Chat.Application.Abstractions.Persistence.Conversations;
using NovaCore.Chat.Application.Features.Support.Commands.ExpireTransfers;
using NovaCore.Chat.Infrastructure.Tenancy;

namespace NovaCore.Chat.Infrastructure.Jobs;

/// <summary>
/// Ends unanswered transfer invitations of the host and of every tenant once a minute
/// </summary>
/// <remarks>
/// A late answer is refused on its own; the job only records the expiry and tells both sides.
/// </remarks>
public sealed class TransferExpiryJob(
    ITenantRunner tenantRunner,
    TimeProvider timeProvider,
    IAppLogger<TransferExpiryJob> logger) : IRecurringJob
{
    public string JobId => "chat-transfer-expiry";
    public string CronExpression => "* * * * *";
    public bool IsInit => false;

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var tenantIds = await tenantRunner.ListAsync(cancellationToken);

        foreach (var tenantId in tenantIds)
        {
            try
            {
                await RunTenantAsync(tenantId, cancellationToken);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                logger.Error(
                    error,
                    "Transfer expiry of tenant {TenantId} failed",
                    tenantId);
            }
        }
    }

    /// <summary>
    /// Expires what is overdue for one tenant, each conversation in its own scope
    /// </summary>
    /// <param name="tenantId">Tenant</param>
    private async Task RunTenantAsync(
        Guid? tenantId,
        CancellationToken ct)
    {
        IReadOnlyList<Guid> conversationIds = [];
        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) =>
            {
                var reads = services.GetRequiredService<IConversationReadService>();
                conversationIds = await reads.ListWithOverdueTransfersAsync(
                    timeProvider.GetUtcNow().UtcDateTime,
                    token);
            },
            ct);

        foreach (var conversationId in conversationIds)
        {
            var command = new ExpireTransfersCommand(conversationId);
            await tenantRunner.RunAsync(
                tenantId,
                (services, token) => services
                    .GetRequiredService<ISender>()
                    .Send(command, token),
                ct);
        }
    }
}
