namespace NovaCore.Chat.Application.Features.Support.Commands.StartSupportConversation;

public sealed record StartSupportConversationCommand(
    string? QueueCode,
    string? Reason,
    MessageDraft? Message) : ICommand<Guid>;
