namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record TransferDto(
    Guid Id,
    Guid ConversationId,
    Guid FromUserId,
    Guid ToUserId,
    TransferStatus Status,
    string Reason,
    DateTime RequestedAt,
    DateTime ExpiresAt,
    DateTime? ResolvedAt)
{
    public static TransferDto From(ConversationTransfer transfer)
        => new(
            transfer.Id,
            transfer.ConversationId,
            transfer.FromUserId,
            transfer.ToUserId,
            transfer.Status,
            transfer.Reason,
            transfer.RequestedAt,
            transfer.ExpiresAt,
            transfer.ResolvedAt);
}
