using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Commands.CreateChannelAccount;

public sealed class CreateChannelAccountHandler(
    IChannelAccountReadService readService,
    IChannelAccountWriteService writeService,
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

        var account = ChannelAccount.Create(
            request.Channel,
            request.ExternalId.Trim(),
            request.Name,
            request.AppId,
            request.SecretKey,
            request.AccessToken,
            request.QueueId);

        var now = timeProvider.GetUtcNow();
        account.SetTokens(
            request.AccessToken,
            request.RefreshToken,
            now + ChannelAccountDefaults.TypedTokenLifetime,
            now);
        await writeService.AddAsync(account, ct);

        return account.Id;
    }
}
