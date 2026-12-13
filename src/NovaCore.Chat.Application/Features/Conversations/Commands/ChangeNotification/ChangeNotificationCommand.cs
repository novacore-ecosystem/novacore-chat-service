namespace NovaCore.Chat.Application.Features.Conversations.Commands.ChangeNotification;

public sealed record ChangeNotificationCommand(
    Guid Id,
    NotificationMode Mode,
    DateTime? MutedUntil) : ICommand;
