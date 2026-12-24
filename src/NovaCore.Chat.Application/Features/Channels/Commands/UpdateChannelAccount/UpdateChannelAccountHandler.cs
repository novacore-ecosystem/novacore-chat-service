using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Commands.UpdateChannelAccount;

public sealed class UpdateChannelAccountHandler(
    IChannelAccountWriteService writeService,
    ISecretProtector protector,
    TimeProvider timeProvider) : ICommandHandler<UpdateChannelAccountCommand>
{
    public async Task Handle(
        UpdateChannelAccountCommand request,
        CancellationToken ct = default)
    {
        // Signing secret
        var hasNewSecret = !string.IsNullOrWhiteSpace(request.SecretKey);
        var secretKey = hasNewSecret
            ? protector.Protect(request.SecretKey!.Trim())
            : null;
        await writeService.UpdateAsync(
            request.Id,
            request.Name,
            request.AppId,
            secretKey,
            request.QueueId,
            request.IsActive,
            ct);

        // Tokens
        var hasNewTokens = !string.IsNullOrWhiteSpace(request.AccessToken);
        if (!hasNewTokens) return;

        var refreshToken = string.IsNullOrWhiteSpace(request.RefreshToken)
            ? null
            : protector.Protect(request.RefreshToken.Trim());
        var now = timeProvider.GetUtcNow();
        await writeService.SetTokensAsync(
            request.Id,
            protector.Protect(request.AccessToken!.Trim()),
            refreshToken,
            now + ChannelAccountDefaults.TypedTokenLifetime,
            now,
            ct);
    }
}
