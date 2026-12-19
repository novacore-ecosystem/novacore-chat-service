namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateQueue;

public sealed class CreateQueueHandler(
    ISupportSetupReadService setupReadService,
    ISupportSetupWriteService setupWriteService) : ICommandHandler<CreateQueueCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateQueueCommand request,
        CancellationToken ct = default)
    {
        var code = QueueCode.Create(request.Code);
        var existing = await setupReadService.ListQueuesAsync(ct);
        if (existing.Any(x => x.Code.Value == code.Value))
            throw new ConflictException($"The queue code '{code.Value}' is already used.");

        var queue = SupportQueue.Create(
            code,
            request.Name,
            request.Description,
            request.SortOrder);
        await setupWriteService.AddQueueAsync(queue, ct);

        return queue.Id;
    }
}
