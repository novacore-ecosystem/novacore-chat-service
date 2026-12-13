namespace NovaCore.Chat.Application.Common;

public sealed record ChatPolicy
{
    /// <summary>How long after sending a message can be taken back.</summary>
    public TimeSpan RecallWindow { get; init; } = TimeSpan.FromHours(24);
    /// <summary>How long a transfer invitation waits.</summary>
    public TimeSpan TransferLifetime { get; init; } = TimeSpan.FromMinutes(5);
}
