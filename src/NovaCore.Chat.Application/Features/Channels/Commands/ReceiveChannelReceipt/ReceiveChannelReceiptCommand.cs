namespace NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelReceipt;

public sealed record ReceiveChannelReceiptCommand(
    ContactChannel Channel,
    string UserExternalId,
    IReadOnlyList<string> ExternalMessageIds,
    ChannelReceiptKind Kind) : ICommand;
