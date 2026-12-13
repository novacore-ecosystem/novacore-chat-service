namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateTag;

public sealed class UpdateTagHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<UpdateTagCommand>
{
    public async Task Handle(
        UpdateTagCommand request,
        CancellationToken ct = default)
    {
        await setupWriteService.UpdateTagAsync(
            request.Id,
            request.Name,
            request.Color,
            request.SortOrder,
            request.IsActive,
            ct);
    }
}
