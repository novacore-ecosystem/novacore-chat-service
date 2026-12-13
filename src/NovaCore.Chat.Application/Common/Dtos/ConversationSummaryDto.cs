namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record ConversationSummaryDto(
    Guid Id,
    ConversationType Type,
    ConversationStatus Status,
    string Title,
    string AvatarUrl,
    Guid? PeerId,
    Guid? ContactId,
    Guid? QueueId,
    Guid? AssigneeId,
    ConversationPriority Priority,
    string Reason,
    DateTime LastActivityAt,
    long LastMessageSequence,
    long UnreadCount,
    NotificationMode? NotificationMode,
    DateTime? MutedUntil,
    MessageDto? LastMessage)
{
    public static ConversationSummaryDto From(ConversationListRow row)
    {
        var unread = row.Conversation.LastMessageSequence - row.Membership.LastReadSequence;
        var lastMessage = row.LastMessage is null
            ? null
            : MessageDto.From(row.LastMessage);

        return From(row.Conversation) with
        {
            PeerId = row.PeerId,
            UnreadCount = Math.Max(unread, 0),
            NotificationMode = row.Membership.NotificationMode,
            MutedUntil = row.Membership.MutedUntil,
            LastMessage = lastMessage,
        };
    }

    public static ConversationSummaryDto From(Conversation conversation)
        => new(
            conversation.Id,
            conversation.Type,
            conversation.Status,
            conversation.Title,
            conversation.AvatarUrl,
            null,
            conversation.ContactId,
            conversation.QueueId,
            conversation.AssigneeId,
            conversation.Priority,
            conversation.Reason,
            conversation.LastActivityAt,
            conversation.LastMessageSequence,
            0,
            null,
            null,
            null);
}
