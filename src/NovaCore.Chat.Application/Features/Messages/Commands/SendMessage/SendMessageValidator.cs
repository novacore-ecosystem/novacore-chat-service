namespace NovaCore.Chat.Application.Features.Messages.Commands.SendMessage;

public sealed class SendMessageValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageValidator()
    {
        RuleFor(x => x.Draft)
            .NotNull()
            .WithMessage("A message is required.");
    }
}
