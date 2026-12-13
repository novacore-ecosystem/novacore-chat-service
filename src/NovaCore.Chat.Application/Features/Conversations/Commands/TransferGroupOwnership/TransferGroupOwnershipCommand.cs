namespace NovaCore.Chat.Application.Features.Conversations.Commands.TransferGroupOwnership;

public sealed record TransferGroupOwnershipCommand(
    Guid Id,
    Guid UserId) : ICommand;
