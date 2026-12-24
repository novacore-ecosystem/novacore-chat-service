using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Features.Channels.Commands.UpdateChannelAccount;

public sealed class UpdateChannelAccountHandler(
    IChannelAccountWriteService writeService) : ICommandHandler<UpdateChannelAccountCommand>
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
            request.AccessToken,
            request.QueueId,
            request.IsActive,
            ct);
    }
}
