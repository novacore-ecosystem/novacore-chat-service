using NovaCore.Chat.Application.Abstractions.Persistence.Configuration;

namespace NovaCore.Chat.Application.Common.Queues;

/// <summary>
/// Creates the first support queue in the current database.
/// </summary>
/// <remarks>
/// Any existing queue means the setup is in the hands of the staff.
/// </remarks>
public sealed class SupportQueueProvisioner(
    ISupportSetupReadService setupReadService,
    ISupportSetupWriteService setupWriteService) : ISupportQueueProvisioner
{
    private const string _code = "general";

    public async Task EnsureDefaultAsync(CancellationToken ct = default)
    {
        var queues = await setupReadService.ListQueuesAsync(ct);
        if (queues.Count > 0) return;

        var code = Code.Create(_code);
        var queue = SupportQueue.Create(
            code,
            "General",
            description: null);
        await setupWriteService.AddQueueAsync(queue, ct);
        await setupWriteService.MakeDefaultQueueAsync(queue.Id, ct);
    }
}
