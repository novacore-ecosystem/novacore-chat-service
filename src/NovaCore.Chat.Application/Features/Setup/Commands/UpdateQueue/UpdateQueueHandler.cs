namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateQueue;

public sealed class UpdateQueueHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<UpdateQueueCommand>
{
    public async Task Handle(
        UpdateQueueCommand request,
        CancellationToken ct = default)
    {
        await setupWriteService.UpdateQueueAsync(
            request.Id,
            request.Name,
            request.Description,
            request.SortOrder,
            request.IsActive,
            ct);
    }
}
