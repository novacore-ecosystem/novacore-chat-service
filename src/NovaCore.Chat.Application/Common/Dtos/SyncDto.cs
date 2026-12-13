namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record SyncDto(
    IReadOnlyList<MessageDto> Messages,
    DateTime NextSince);
