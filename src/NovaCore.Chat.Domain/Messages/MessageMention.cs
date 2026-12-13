using NovaCore.Chat.Domain.Messages.Enums;
using NovaCore.Chat.Domain.Messages.ValueObjects;

namespace NovaCore.Chat.Domain.Messages;

public sealed class MessageMention : BaseEntity<Guid>
{
    /// <summary>Message of the mention.</summary>
    public Guid MessageId { get; private set; }
    /// <summary>Named person; empty means everyone.</summary>
    public Guid? ParticipantId { get; private set; }
    /// <summary>First character of the name in the text.</summary>
    public int Offset { get; private set; }
    /// <summary>Length of the name in the text.</summary>
    public int Length { get; private set; }

    private MessageMention()
    {
    }

    /// <summary>
    /// Creates a mention.
    /// </summary>
    /// <param name="messageId">Message id</param>
    /// <param name="mention">Mention</param>
    /// <returns>The mention</returns>
    internal static MessageMention Create(
        Guid messageId,
        NewMention mention)
    {
        if (mention.Offset < 0 || mention.Length <= 0)
            throw ExceptionFactory.InvalidRange("A mention needs a position in the text.");

        return new MessageMention
        {
            Id = Guid.CreateVersion7(),
            MessageId = messageId,
            ParticipantId = mention.ParticipantId,
            Offset = mention.Offset,
            Length = mention.Length,
        };
    }
}
