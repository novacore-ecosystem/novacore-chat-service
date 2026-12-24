using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Commands.CreateChannelAccount;

public sealed class CreateChannelAccountHandler(
    IChannelAccountReadService readService,
    IChannelAccountWriteService writeService,
    ISecretProtector protector,
    TimeProvider timeProvider) : ICommandHandler<CreateChannelAccountCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateChannelAccountCommand request,
        CancellationToken ct = default)
    {
        var existing = await readService.FindActiveAsync(
            request.Channel,
            request.ExternalId.Trim(),
            ct);
        if (existing is not null)
            throw new ConflictException("The account is already connected.");

        // Secrets are stored protected
        var secretKey = protector.Protect(request.SecretKey.Trim());
        var accessToken = protector.Protect(request.AccessToken.Trim());
        var refreshToken = string.IsNullOrWhiteSpace(request.RefreshToken)
            ? null
            : protector.Protect(request.RefreshToken.Trim());

        var account = ChannelAccount.Create(
            request.Channel,
            request.ExternalId.Trim(),
            request.Name,
            request.AppId,
            secretKey,
            accessToken,
            request.QueueId);

        var now = timeProvider.GetUtcNow();
        account.SetTokens(
            accessToken,
            refreshToken,
            now + ChannelAccountDefaults.TypedTokenLifetime,
            now);
        await writeService.AddAsync(account, ct);

        return account.Id;
    }
}
