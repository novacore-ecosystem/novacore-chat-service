namespace NovaCore.Chat.Application.Features.Support.Commands.RateConversation;

public sealed record RateConversationCommand(
    Guid Id,
    byte Stars,
    string? Comment) : ICommand;
