using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Channels;

public sealed class ChannelMessageService(ChannelMessengerResolver resolver) : IChannelMessageService
{
    public async Task<string?> SendTextAsync(
        ChannelAccount account,
        string externalUserId,
        string text,
        CancellationToken ct = default)
    {
        var messenger = resolver.Resolve(account.Channel);

        return await messenger.SendTextAsync(
            account,
            externalUserId,
            text,
            ct);
    }

    public async Task<ChannelUserProfile?> GetUserProfileAsync(
        ChannelAccount account,
        string externalUserId,
        CancellationToken ct = default)
    {
        var messenger = resolver.Resolve(account.Channel);

        return await messenger.GetUserProfileAsync(
            account,
            externalUserId,
            ct);
    }
}
