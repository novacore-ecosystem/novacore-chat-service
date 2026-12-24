using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.Domain.Messages;

public sealed class Message : AggregateRoot<Guid>
{
    /// <summary>Longest text</summary>
    public const int MaxContentLength = 10000;
    /// <summary>Longest client message id</summary>
    public const int MaxClientMessageIdLength = 100;
    /// <summary>Longest id a channel gives a message</summary>
    public const int MaxExternalMessageIdLength = 100;
    /// <summary>Most attachments of one message</summary>
    public const int MaxAttachments = 20;
    /// <summary>Most mentions of one message</summary>
    public const int MaxMentions = 50;

    /// <summary>Conversation of the message</summary>
    public Guid ConversationId { get; private set; }
    /// <summary>Position in the conversation</summary>
    public long Sequence { get; private set; }
    /// <summary>Whom the message speaks for; empty for the system</summary>
    public Guid? SenderId { get; private set; }
    /// <summary>Kind of sender</summary>
    public SenderType SenderType { get; private set; }
    /// <summary>Who actually performed the action</summary>
    public Guid? ActorId { get; private set; }
    /// <summary>Id the client chose, so a retry does not repeat the message</summary>
    public string ClientMessageId { get; private set; } = string.Empty;
    /// <summary>Id the messaging channel gave the message when it was delivered there; empty for messages that never left NovaCore</summary>
    public string? ExternalMessageId { get; private set; }
    /// <summary>Kind of message</summary>
    public MessageType Type { get; private set; }
    /// <summary>Text; kept after a recall</summary>
    public string Content { get; private set; } = string.Empty;
    /// <summary>How the text is written</summary>
    public MessageFormat Format { get; private set; }
    /// <summary>Visible or taken back</summary>
    public MessageStatus Status { get; private set; }
    /// <summary>When it was taken back</summary>
    public DateTime? RecalledAt { get; private set; }
    /// <summary>Whether it answers or copies another message</summary>
    public ReferenceType? ReferenceType { get; private set; }
    /// <summary>The other message</summary>
    public Guid? ReferenceMessageId { get; private set; }
    /// <summary>Attached files</summary>
    public ICollection<MessageAttachment> Attachments { get; private set; } = [];
    /// <summary>Named people</summary>
    public ICollection<MessageMention> Mentions { get; private set; } = [];
    /// <summary>Reactions of people</summary>
    public ICollection<MessageReaction> Reactions { get; private set; } = [];

    private Message()
    {
    }

    #region Writing

    // Creating and taking back a message

    /// <summary>
    /// Writes a message of a person
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="sequence">Position in the conversation</param>
    /// <param name="senderId">Sender</param>
    /// <param name="senderType">Kind of sender</param>
    /// <param name="draft">What is sent</param>
    /// <returns>The message</returns>
    public static Message Create(
        Guid conversationId,
        long sequence,
        Guid senderId,
        SenderType senderType,
        MessageDraft draft)
    {
        if (draft.Type == MessageType.System)
            throw ExceptionFactory.InvalidState("System messages are written by the service.");

        var attachments = draft.Attachments ?? [];
        var mentions = draft.Mentions ?? [];
        if (attachments.Count > MaxAttachments || mentions.Count > MaxMentions)
            throw ExceptionFactory.ValueTooLarge($"A message holds at most {MaxAttachments} attachments and {MaxMentions} mentions.");

        var content = Guard.Optional(
            draft.Content,
            MaxContentLength,
            "Message");
        if (content.Length == 0 && attachments.Count == 0)
            throw ExceptionFactory.RequiredField("A message needs text or an attachment.");

        if (draft.ReferenceType is null != draft.ReferenceMessageId is null)
            throw ExceptionFactory.InvalidState("A reference needs both its kind and the message.");

        var message = new Message
        {
            Id = Guid.CreateVersion7(),
            ConversationId = conversationId,
            Sequence = sequence,
            SenderId = senderId,
            SenderType = senderType,
            ActorId = senderId,
            ClientMessageId = Guard.Required(
                draft.ClientMessageId,
                MaxClientMessageIdLength,
                "Client message id"),
            Type = draft.Type,
            Content = content,
            Format = draft.Format,
            Status = MessageStatus.Active,
            ReferenceType = draft.ReferenceType,
            ReferenceMessageId = draft.ReferenceMessageId,
        };
        foreach (var attachment in attachments)
            message.Attachments.Add(
                MessageAttachment.Create(message.Id, attachment));
        foreach (var mention in mentions)
            message.Mentions.Add(MessageMention.Create(message.Id, mention));

        return message;
    }

    /// <summary>
    /// Writes a notice of the service about something a person did
    /// </summary>
    /// <param name="conversationId">Conversation id</param>
    /// <param name="sequence">Position in the conversation</param>
    /// <param name="actorId">Who did it</param>
    /// <param name="content">Notice</param>
    /// <returns>The message</returns>
    public static Message CreateNotice(
        Guid conversationId,
        long sequence,
        Guid? actorId,
        string content)
    {
        var id = Guid.CreateVersion7();

        return new Message
        {
            Id = id,
            ConversationId = conversationId,
            Sequence = sequence,
            SenderType = SenderType.System,
            ActorId = actorId,
            ClientMessageId = id.ToString("N"),
            Type = MessageType.System,
            Content = Guard.Required(
                content,
                MaxContentLength,
                "Notice"),
            Format = MessageFormat.PlainText,
            Status = MessageStatus.Active,
        };
    }

    /// <summary>
    /// Takes the message back for everyone
    /// </summary>
    /// <param name="senderId">Who asks</param>
    /// <param name="now">Current time</param>
    /// <param name="window">How long after sending it is allowed</param>
    public void Recall(
        Guid senderId,
        DateTime now,
        TimeSpan window)
    {
        if (SenderId != senderId)
            throw ExceptionFactory.InvalidState("Only the sender can recall a message.");

        EnsureActive();
        if (now - CreatedAt > window)
            throw ExceptionFactory.InvalidState("The message is too old to recall.");

        Status = MessageStatus.Recalled;
        RecalledAt = now;
    }

    /// <summary>
    /// Records the id the messaging channel gave the delivered message
    /// </summary>
    /// <param name="externalMessageId">Id on the channel</param>
    public void LinkExternalMessage(string externalMessageId)
    {
        ExternalMessageId = Guard.Required(
            externalMessageId,
            MaxExternalMessageIdLength,
            "External message id");
    }

    #endregion

    #region Reactions

    // One reaction per person

    /// <summary>
    /// Sets the reaction of a person, replacing an earlier one
    /// </summary>
    /// <param name="participantId">Person</param>
    /// <param name="type">Reaction</param>
    public void React(
        Guid participantId,
        ReactionType type)
    {
        EnsureActive();
        var reaction = Reactions.FirstOrDefault(x => x.ParticipantId == participantId);
        if (reaction is not null)
        {
            reaction.Change(type);
            return;
        }

        var added = MessageReaction.Create(
            Id,
            participantId,
            type);
        Reactions.Add(added);
    }

    /// <summary>
    /// Removes the reaction of a person
    /// </summary>
    /// <param name="participantId">Person</param>
    public void RemoveReaction(Guid participantId)
    {
        var reaction = Reactions.FirstOrDefault(x => x.ParticipantId == participantId);
        if (reaction is not null)
            Reactions.Remove(reaction);
    }

    #endregion

    /// <summary>
    /// Stops changes to a recalled message
    /// </summary>
    private void EnsureActive()
    {
        if (Status != MessageStatus.Active)
            throw ExceptionFactory.InvalidStatus("The message was recalled.");
    }
}
