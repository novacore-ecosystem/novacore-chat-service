namespace NovaCore.Chat.Application.Features.Channels;

/// <summary>
/// Values assumed when an admin types tokens by hand
/// </summary>
public static class ChannelAccountDefaults
{
    /// <summary>Lifetime assumed for a typed access token, shorter than what platforms grant so renewal starts early</summary>
    public static readonly TimeSpan TypedTokenLifetime = TimeSpan.FromHours(24);
}
