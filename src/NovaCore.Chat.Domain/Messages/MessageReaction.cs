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

    internal void Change(ReactionType type) => Type = type;
}
