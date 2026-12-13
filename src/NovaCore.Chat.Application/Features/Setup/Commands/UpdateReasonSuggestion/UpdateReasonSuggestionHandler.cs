namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateReasonSuggestion;

public sealed class UpdateReasonSuggestionHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<UpdateReasonSuggestionCommand>
{
    public async Task Handle(
        UpdateReasonSuggestionCommand request,
        CancellationToken ct = default)
    {
        await setupWriteService.UpdateReasonSuggestionAsync(
            request.Id,
            request.SortOrder,
            request.IsActive,
            request.Texts,
            ct);
    }
}
