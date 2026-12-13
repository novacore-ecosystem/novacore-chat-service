namespace NovaCore.Chat.Application.Features.Support.Commands.RejectTransfer;

public sealed record RejectTransferCommand(
    Guid Id,
    Guid TransferId) : ICommand;
