namespace NovaCore.Chat.Application.Features.Conversations.Commands.CreateGroupConversation;

public sealed class CreateGroupConversationValidator : AbstractValidator<CreateGroupConversationCommand>
{
    public CreateGroupConversationValidator()
    {
        RuleFor(x => x.MemberIds)
            .NotNull()
            .WithMessage("Member ids are required; send an empty list for none.");
    }
}
