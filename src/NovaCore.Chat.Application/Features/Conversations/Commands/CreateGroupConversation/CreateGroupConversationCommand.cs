namespace NovaCore.Chat.Application.Features.Conversations.Commands.CreateGroupConversation;

public sealed record CreateGroupConversationCommand(
    string Title,
    Guid[] MemberIds) : ICommand<Guid>;
