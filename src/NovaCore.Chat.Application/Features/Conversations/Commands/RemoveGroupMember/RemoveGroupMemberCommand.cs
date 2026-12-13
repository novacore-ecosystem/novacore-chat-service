namespace NovaCore.Chat.Application.Features.Conversations.Commands.RemoveGroupMember;

public sealed record RemoveGroupMemberCommand(
    Guid Id,
    Guid UserId) : ICommand;
