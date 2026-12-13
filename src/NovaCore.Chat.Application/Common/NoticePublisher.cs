namespace NovaCore.Chat.Application.Common;

/// <summary>
/// Writes a notice into a conversation and pushes it to its members.
/// </summary>
public sealed class NoticePublisher(
    IMessageWriteService messageWriteService,
    IChatNotifier notifier)
{
    /// <summary>
    /// Posts one notice.
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="actorId">Who caused it</param>
    /// <param name="content">Notice code, with its subject after a colon</param>
    public async Task PostAsync(
        Guid conversationId,
        Guid? actorId,
        string content,
        CancellationToken ct = default)
    {
        var sent = await messageWriteService.AddNoticeAsync(
            conversationId,
            actorId,
            content,
            ct);
        var recipients = ConversationAccess.ActiveIds(sent.Conversation);
        var message = MessageDto.From(sent.Message);
        await notifier.NotifyAsync(
            recipients,
            ChatEvents.MessageReceived,
            message,
            ct);
    }
}
