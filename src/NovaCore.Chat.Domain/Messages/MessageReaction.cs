using NovaCore.Chat.Domain.Messages.Enums;

namespace NovaCore.Chat.Domain.Messages;

public sealed class MessageReaction : BaseEntity
{
    /// <summary>Message reacted to.</summary>
    public Guid MessageId { get; private set; }
    /// <summary>Person who reacted.</summary>
    public Guid ParticipantId { get; private set; }
    /// <summary>Reaction.</summary>
    public ReactionType Type { get; private set; }

    private MessageReaction()
    {
    }

    /// <summary>
    /// Creates a reaction.
    /// </summary>
    /// <param name="messageId">Message id</param>
    /// <param name="participantId">Participant id</param>
    /// <param name="type">Type</param>
    /// <returns>The reaction</returns>
    internal static MessageReaction Create(
        Guid messageId,
        Guid participantId,
        ReactionType type)
        => new()
        {
            MessageId = messageId,
            ParticipantId = participantId,
            Type = type,
        };

    /// <summary>
    /// Changes the reaction.
    /// </summary>
    /// <param name="type">Type</param>
    internal void Change(ReactionType type) => Type = type;
}
