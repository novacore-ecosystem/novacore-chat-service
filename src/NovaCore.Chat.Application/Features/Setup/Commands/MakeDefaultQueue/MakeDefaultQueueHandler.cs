namespace NovaCore.Chat.Application.Features.Setup.Commands.MakeDefaultQueue;

public sealed class MakeDefaultQueueHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<MakeDefaultQueueCommand>
{
    public async Task Handle(
        MakeDefaultQueueCommand request,
        CancellationToken ct = default)
    {
        await setupWriteService.MakeDefaultQueueAsync(request.Id, ct);
    }
}
