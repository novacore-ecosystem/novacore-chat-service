namespace NovaCore.Chat.Application.Features.Channels.Commands.UpdateChannelAccount;

public sealed record UpdateChannelAccountCommand(
    Guid Id,
    string Name,
    string AppId,
    string? SecretKey,
    string? AccessToken,
    string? RefreshToken,
    Guid? QueueId,
    bool IsActive) : ICommand;
