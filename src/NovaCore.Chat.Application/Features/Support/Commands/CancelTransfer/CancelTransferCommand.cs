namespace NovaCore.Chat.Application.Features.Support.Commands.CancelTransfer;

public sealed record CancelTransferCommand(
    Guid Id,
    Guid TransferId) : ICommand;
