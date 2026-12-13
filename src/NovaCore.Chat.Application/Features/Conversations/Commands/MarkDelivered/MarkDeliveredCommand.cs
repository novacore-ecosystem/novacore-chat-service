namespace NovaCore.Chat.Application.Features.Conversations.Commands.MarkDelivered;

public sealed record MarkDeliveredCommand(
    Guid Id,
    long Sequence) : ICommand;
