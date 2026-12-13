namespace NovaCore.Chat.Application.Features.Setup.Commands.UpdateReasonSuggestion;

public sealed class UpdateReasonSuggestionValidator : AbstractValidator<UpdateReasonSuggestionCommand>
{
    public UpdateReasonSuggestionValidator()
    {
        RuleFor(x => x.Texts)
            .NotNull()
            .WithMessage("Texts are required.");
    }
}
