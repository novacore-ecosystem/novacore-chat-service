namespace NovaCore.Chat.Application.Features.Support.Commands.SetConversationTags;

public sealed class SetConversationTagsValidator : AbstractValidator<SetConversationTagsCommand>
{
    public SetConversationTagsValidator()
    {
        RuleFor(x => x.TagIds)
            .NotNull()
            .WithMessage("Label ids are required; send an empty list to clear them.");
    }
}
