namespace NovaCore.Chat.Application.Features.Support.Commands.ExpireTransfers;

public sealed record ExpireTransfersCommand(Guid Id) : ICommand;
