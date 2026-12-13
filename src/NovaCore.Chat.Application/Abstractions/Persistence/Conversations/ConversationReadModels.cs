namespace NovaCore.Chat.Application.Abstractions.Persistence.Conversations;

public sealed record ConversationListRow(
    Conversation Conversation,
    ConversationParticipant Membership,
    Message? LastMessage,
    Guid? PeerId);

public sealed record SupportSearch(
    ConversationStatus? Status,
    Guid? QueueId,
    Guid? AssigneeId,
    Guid? ContactId,
    Guid? TagId);
