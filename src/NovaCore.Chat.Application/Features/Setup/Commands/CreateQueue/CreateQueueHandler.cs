namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateQueue;

public sealed class CreateQueueHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<CreateQueueCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateQueueCommand request,
        CancellationToken ct = default)
    {
        var code = Code.Create(request.Code);
        var queue = SupportQueue.Create(
            code,
            request.Name,
            request.Description,
            request.SortOrder);
        await setupWriteService.AddQueueAsync(queue, ct);

        return queue.Id;
    }
}
