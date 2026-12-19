namespace NovaCore.Chat.Application.Features.Conversations.Commands.CreateDirectConversation;

public sealed record CreateDirectConversationCommand(
    Guid OtherUserId) : ICommand<Guid>;
