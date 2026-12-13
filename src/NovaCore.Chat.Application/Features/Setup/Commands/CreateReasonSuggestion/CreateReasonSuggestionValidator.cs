namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateReasonSuggestion;

public sealed class CreateReasonSuggestionValidator : AbstractValidator<CreateReasonSuggestionCommand>
{
    public CreateReasonSuggestionValidator()
    {
        RuleFor(x => x.Texts)
            .NotNull()
            .WithMessage("Texts are required.");
    }
}
