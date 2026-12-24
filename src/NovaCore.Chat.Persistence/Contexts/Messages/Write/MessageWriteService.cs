using NovaCore.Chat.Application.Abstractions.Persistence.Messages;
using NovaCore.Chat.Persistence.Contexts.Conversations.Repositories;
using NovaCore.Chat.Persistence.Contexts.Messages.Repositories;

namespace NovaCore.Chat.Persistence.Contexts.Messages.Write;

public sealed class MessageWriteService(
    IConversationRepository conversationRepository,
    IMessageRepository messageRepository,
    ChatDbContext context,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IMessageWriteService, IPersistenceService
{
    public async Task<SentMessage> SendAsync(
        Guid conversationId,
        Guid senderId,
        SenderType senderType,
        MessageDraft draft,
        CancellationToken ct = default)
    {
        SentMessage sent = null!;
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                // The lock makes positions gapless and lets retries of one message see each other
                var conversation = await conversationRepository.LockAsync(
                    conversationId,
                    query => query.Include(x => x.Participants),
                    ct);

                var existing = await context.Messages
                    .AsNoTracking()
                    .Include(x => x.Attachments)
                    .Include(x => x.Mentions)
                    .FirstOrDefaultAsync(
                        x => x.ConversationId == conversationId
                            && x.SenderId == senderId
                            && x.ClientMessageId == draft.ClientMessageId,
                        ct);
                if (existing is not null)
                {
                    sent = new SentMessage(
                        existing,
                        conversation,
                        IsNew: false);
                    return;
                }

                var sequence = NextSequence(conversation);
                var message = Message.Create(
                    conversationId,
                    sequence,
                    senderId,
                    senderType,
                    draft);
                await messageRepository.AddAsync(message, ct);
                conversation.FindActive(senderId)?.MarkRead(sequence);

                sent = new SentMessage(
                    message,
                    conversation,
                    IsNew: true);
            },
            ct: ct);

        return sent;
    }

    public async Task<SentMessage> AddNoticeAsync(
        Guid conversationId,
        Guid? actorId,
        string content,
        CancellationToken ct = default)
    {
        SentMessage sent = null!;
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                var conversation = await conversationRepository.LockAsync(
                    conversationId,
                    query => query.Include(x => x.Participants),
                    ct);

                var message = Message.CreateNotice(
                    conversationId,
                    NextSequence(conversation),
                    actorId,
                    content);
                await messageRepository.AddAsync(message, ct);

                sent = new SentMessage(
                    message,
                    conversation,
                    IsNew: true);
            },
            ct: ct);

        return sent;
    }

    public async Task RecallAsync(
        Guid id,
        Guid senderId,
        TimeSpan window,
        CancellationToken ct = default)
    {
        await messageRepository.UpdateAsync(
            id,
            x => x.Recall(
                senderId,
                timeProvider.GetUtcNow().UtcDateTime,
                window),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ReactAsync(
        Guid id,
        Guid participantId,
        ReactionType type,
        CancellationToken ct = default)
    {
        await messageRepository.UpdateAsync(
            id,
            IncludeReactions,
            x =>
            {
                x.React(participantId, type);
                x.Touch();
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveReactionAsync(
        Guid id,
        Guid participantId,
        CancellationToken ct = default)
    {
        await messageRepository.UpdateAsync(
            id,
            IncludeReactions,
            x =>
            {
                x.RemoveReaction(participantId);
                x.Touch();
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task HideAsync(
        Guid id,
        Guid participantId,
        CancellationToken ct = default)
    {
        var isHidden = await context.HiddenMessages.AnyAsync(
            x => x.MessageId == id && x.ParticipantId == participantId,
            ct);
        if (isHidden) return;

        var hidden = HiddenMessage.Create(id, participantId);
        context.HiddenMessages.Add(hidden);
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Takes the next position of a locked conversation, refusing closed ones
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <returns>The position</returns>
    private long NextSequence(Conversation conversation)
    {
        conversation.EnsureNotClosed();

        return conversation.Advance(timeProvider.GetUtcNow().UtcDateTime);
    }

    /// <summary>
    /// Loads the reactions
    /// </summary>
    /// <param name="query">Query</param>
    /// <returns>The query</returns>
    private static IQueryable<Message> IncludeReactions(
        IQueryable<Message> query)
        => query.Include(x => x.Reactions);

    public async Task LinkExternalMessageAsync(
        Guid id,
        string externalMessageId,
        CancellationToken ct = default)
    {
        await messageRepository.UpdateAsync(
            id,
            x => x.LinkExternalMessage(externalMessageId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
