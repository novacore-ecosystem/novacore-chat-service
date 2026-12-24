using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Features.Channels;

public sealed record ChannelAccountDto(
    Guid Id,
    string Channel,
    string ExternalId,
    string Name,
    string AppId,
    Guid? QueueId,
    bool IsActive,
    bool HasRefreshToken,
    DateTimeOffset? AccessTokenExpiresAt,
    DateTimeOffset? TokensUpdatedAt,
    bool NeedsReauthorization)
{
    public static ChannelAccountDto From(ChannelAccount account) => new(
        account.Id,
        account.Channel.ToString(),
        account.ExternalId,
        account.Name,
        account.AppId,
        account.QueueId,
        account.IsActive,
        account.RefreshToken.Length > 0,
        account.AccessTokenExpiresAt,
        account.TokensUpdatedAt,
        account.NeedsReauthorization);
}
