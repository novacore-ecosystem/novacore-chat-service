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
        string secretKey,
        string accessToken,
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
                    accessToken,
                    queueId);
                account.SetActive(isActive);
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
