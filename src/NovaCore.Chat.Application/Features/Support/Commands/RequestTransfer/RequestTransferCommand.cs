namespace NovaCore.Chat.Application.Features.Support.Commands.RequestTransfer;

public sealed record RequestTransferCommand(
    Guid Id,
    Guid ToUserId,
    string? Reason) : ICommand<TransferDto>;
