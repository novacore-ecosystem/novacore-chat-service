using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Persistence.Contexts.Channels.Repositories;

namespace NovaCore.Chat.Persistence.Contexts.Channels.Write;

public sealed class ChannelAccountWriteService(
    IChannelAccountRepository repository,
    IUnitOfWork unitOfWork) : IChannelAccountWriteService, IPersistenceService
{
    public async Task AddAsync(
        ChannelAccount account,
        CancellationToken ct = default)
    {
        await repository.AddAsync(account, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        string appId,
        string? secretKey,
        Guid? queueId,
        bool isActive,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account =>
            {
                account.Update(
                    name,
                    appId,
                    secretKey,
                    queueId);
                account.SetActive(isActive);
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetTokensAsync(
        Guid id,
        string accessToken,
        string? refreshToken,
        DateTimeOffset? expiresAt,
        DateTimeOffset now,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.SetTokens(
                accessToken,
                refreshToken,
                expiresAt,
                now),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RequireReauthorizationAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.RequireReauthorization(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
