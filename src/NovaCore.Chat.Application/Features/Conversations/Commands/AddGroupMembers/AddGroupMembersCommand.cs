namespace NovaCore.Chat.Application.Features.Conversations.Commands.AddGroupMembers;

public sealed record AddGroupMembersCommand(
    Guid Id,
    Guid[] UserIds) : ICommand;
