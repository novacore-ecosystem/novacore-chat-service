namespace NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelMessage;

public sealed record ReceiveChannelMessageCommand(
    ContactChannel Channel,
    string AccountExternalId,
    string SenderExternalId,
    string SenderName,
    string MessageId,
    string Text) : ICommand<bool>;
