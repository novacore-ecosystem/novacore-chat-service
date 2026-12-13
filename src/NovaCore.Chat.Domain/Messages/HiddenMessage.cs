namespace NovaCore.Chat.Domain.Messages;

public sealed class HiddenMessage : BaseEntity
{
    /// <summary>Hidden message.</summary>
    public Guid MessageId { get; private set; }
    /// <summary>Person who hid it from their own view.</summary>
    public Guid ParticipantId { get; private set; }

    private HiddenMessage()
    {
    }

    /// <summary>
    /// Hides a message from one person only.
    /// </summary>
    /// <param name="messageId">Message id</param>
    /// <param name="participantId">Person</param>
    /// <returns>The record</returns>
    public static HiddenMessage Create(
        Guid messageId,
        Guid participantId)
        => new()
        {
            MessageId = messageId,
            ParticipantId = participantId,
        };
}
