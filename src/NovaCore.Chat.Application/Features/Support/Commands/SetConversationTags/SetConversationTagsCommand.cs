namespace NovaCore.Chat.Application.Features.Support.Commands.SetConversationTags;

public sealed record SetConversationTagsCommand(
    Guid Id,
    Guid[] TagIds) : ICommand;
