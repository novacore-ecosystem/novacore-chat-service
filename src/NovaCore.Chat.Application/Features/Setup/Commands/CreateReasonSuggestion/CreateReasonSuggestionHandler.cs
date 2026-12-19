namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateReasonSuggestion;

public sealed class CreateReasonSuggestionHandler(
    ISupportSetupReadService setupReadService,
    ISupportSetupWriteService setupWriteService) : ICommandHandler<CreateReasonSuggestionCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateReasonSuggestionCommand request,
        CancellationToken ct = default)
    {
        var code = ReasonCode.Create(request.Code);
        var existing = await setupReadService.ListReasonSuggestionsAsync(ct);
        if (existing.Any(x => x.Code.Value == code.Value))
            throw new ConflictException($"The reason suggestion code '{code.Value}' is already used.");

        var suggestion = ReasonSuggestion.Create(code, request.SortOrder);
        suggestion.SetTexts(request.Texts);
        await setupWriteService.AddReasonSuggestionAsync(suggestion, ct);

        return suggestion.Id;
    }
}
