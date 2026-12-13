namespace NovaCore.Chat.Application.Common.Queues;

public interface ISupportQueueProvisioner
{
    /// <summary>
    /// Adds the default queue when there is none, so support works from the start.
    /// </summary>
    Task EnsureDefaultAsync(CancellationToken ct = default);
}
