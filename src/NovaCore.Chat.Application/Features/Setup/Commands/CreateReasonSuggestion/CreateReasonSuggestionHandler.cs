namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateReasonSuggestion;

public sealed class CreateReasonSuggestionHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<CreateReasonSuggestionCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateReasonSuggestionCommand request,
        CancellationToken ct = default)
    {
        var code = Code.Create(request.Code);
        var suggestion = ReasonSuggestion.Create(code, request.SortOrder);
        suggestion.SetTexts(request.Texts);
        await setupWriteService.AddReasonSuggestionAsync(suggestion, ct);

        return suggestion.Id;
    }
}
