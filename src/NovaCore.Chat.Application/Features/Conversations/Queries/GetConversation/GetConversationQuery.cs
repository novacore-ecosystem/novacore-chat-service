namespace NovaCore.Chat.Application.Features.Conversations.Queries.GetConversation;

public sealed record GetConversationQuery(Guid Id) : IQuery<ConversationDto>;
