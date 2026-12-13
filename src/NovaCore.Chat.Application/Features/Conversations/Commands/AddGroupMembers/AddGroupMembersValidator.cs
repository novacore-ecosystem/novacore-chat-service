namespace NovaCore.Chat.Application.Features.Conversations.Commands.AddGroupMembers;

public sealed class AddGroupMembersValidator : AbstractValidator<AddGroupMembersCommand>
{
    public AddGroupMembersValidator()
    {
        RuleFor(x => x.UserIds)
            .NotNull()
            .WithMessage("User ids are required.");
    }
}
