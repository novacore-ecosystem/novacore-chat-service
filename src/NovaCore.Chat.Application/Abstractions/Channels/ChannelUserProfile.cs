namespace NovaCore.Chat.Application.Abstractions.Channels;

public sealed record ChannelUserProfile(
    string ExternalId,
    string Name,
    string? AvatarUrl);
