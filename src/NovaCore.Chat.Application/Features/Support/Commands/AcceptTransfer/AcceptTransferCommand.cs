namespace NovaCore.Chat.Application.Features.Support.Commands.AcceptTransfer;

public sealed record AcceptTransferCommand(
    Guid Id,
    Guid TransferId) : ICommand;
