using System.Text.Json;

namespace NovaCore.Chat.Application.Webhooks;

/// <summary>
/// Event received from a messaging platform through its webhook
/// </summary>
public interface IWebhookEvent : INotification
{
    /// <summary>Id of the platform account the event is about</summary>
    string AccountId { get; }

    /// <summary>Timestamp sent with the event</summary>
    string Timestamp { get; }
}

/// <summary>
/// Webhook event that declares which platform event it is and how to read it
/// </summary>
/// <typeparam name="TSelf">The event type itself</typeparam>
public interface IWebhookEvent<TSelf> : IWebhookEvent
    where TSelf : IWebhookEvent<TSelf>
{
    /// <summary>Platform that sends the event</summary>
    static abstract ContactChannel Channel { get; }

    /// <summary>Name the platform gives the event</summary>
    static abstract string EventName { get; }

    /// <summary>
    /// Reads the event from a webhook body
    /// </summary>
    /// <param name="root">Root element of the body</param>
    /// <returns>The event, or null when the body lacks what the event needs</returns>
    static abstract TSelf? Read(JsonElement root);
}
