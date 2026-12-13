namespace NovaCore.Chat.Application.Features.Conversations.Commands.RenameGroup;

public sealed record RenameGroupCommand(
    Guid Id,
    string Title,
    string? Description,
    string? AvatarUrl) : ICommand;
