namespace NovaCore.Chat.Application.Features.Support.Queries.ListMyTransfers;

public sealed record ListMyTransfersQuery : IQuery<IReadOnlyList<TransferDto>>;
