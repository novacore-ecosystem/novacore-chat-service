namespace NovaCore.Chat.Application.Common;

public static class ChatEvents
{
    /// <summary>A message arrived.</summary>
    public const string MessageReceived = "message.received";
    /// <summary>A message was taken back or its reactions changed.</summary>
    public const string MessageChanged = "message.changed";
    /// <summary>The reader hid a message on another device.</summary>
    public const string MessageHidden = "message.hidden";
    /// <summary>Someone's delivery or read mark moved.</summary>
    public const string ReceiptUpdated = "receipt.updated";
    /// <summary>Details, members, pins or state of a conversation changed.</summary>
    public const string ConversationChanged = "conversation.changed";
    /// <summary>A transfer invitation was sent or answered.</summary>
    public const string TransferChanged = "transfer.changed";
    /// <summary>The support queue changed.</summary>
    public const string QueueChanged = "queue.changed";
}
