namespace NovaCore.Chat.Application.Abstractions.Channels;

public enum ChannelFailureReason
{
    /// <summary>The channel gave no reason NovaCore knows</summary>
    Unknown = 1,
    /// <summary>The tenant must connect the account again</summary>
    NeedsReauthorization = 2,
    /// <summary>The channel limits how often it is called</summary>
    RateLimited = 3,
    /// <summary>The customer has not interacted recently enough to receive the message</summary>
    OutsideMessagingWindow = 4,
    /// <summary>The customer cannot be reached on the channel</summary>
    CustomerUnreachable = 5,
    /// <summary>The channel refuses the message content or its size</summary>
    InvalidMessage = 6,
    /// <summary>A quota or a payment of the account is exhausted</summary>
    QuotaOrBilling = 7,
}
