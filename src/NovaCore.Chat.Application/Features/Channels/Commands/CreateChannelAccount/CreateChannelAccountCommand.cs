namespace NovaCore.Chat.Application.Features.Channels.Commands.CreateChannelAccount;

public sealed record CreateChannelAccountCommand(
    ContactChannel Channel,
    string ExternalId,
    string Name,
    string AppId,
    string SecretKey,
    string AccessToken,
    string? RefreshToken,
    Guid? QueueId) : ICommand<Guid>;
