using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Commands.UpdateChannelAccount;

public sealed class UpdateChannelAccountHandler(
    IChannelAccountWriteService writeService,
    TimeProvider timeProvider) : ICommandHandler<UpdateChannelAccountCommand>
{
    public async Task Handle(
        UpdateChannelAccountCommand request,
        CancellationToken ct = default)
    {
        await writeService.UpdateAsync(
            request.Id,
            request.Name,
            request.AppId,
            request.SecretKey,
            request.QueueId,
            request.IsActive,
            ct);

        var hasNewTokens = !string.IsNullOrWhiteSpace(request.AccessToken);
        if (!hasNewTokens) return;

        var now = timeProvider.GetUtcNow();
        await writeService.SetTokensAsync(
            request.Id,
            request.AccessToken!,
            request.RefreshToken,
            now + ChannelAccountDefaults.TypedTokenLifetime,
            now,
            ct);
    }
}
