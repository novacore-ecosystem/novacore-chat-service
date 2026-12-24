using System.Reflection;
using System.Text.Json;

namespace NovaCore.Chat.Application.Webhooks;

/// <summary>
/// Finds how to read a webhook event from the platform and the name of the event
/// </summary>
/// <remarks>
/// Built once from the event types of an assembly, so a new event is a new type and nothing else.
/// </remarks>
public sealed class WebhookEventRegistry
{
    private readonly Dictionary<(ContactChannel, string), Func<JsonElement, IWebhookEvent?>> _readers = [];

    /// <summary>
    /// Builds the registry from every event type of an assembly
    /// </summary>
    /// <param name="assembly">Assembly holding the event types</param>
    /// <returns>The registry</returns>
    public static WebhookEventRegistry FromAssembly(Assembly assembly)
    {
        var registry = new WebhookEventRegistry();
        var add = typeof(WebhookEventRegistry).GetMethod(
            nameof(Add),
            BindingFlags.Instance | BindingFlags.NonPublic)!;

        var eventTypes = assembly
            .GetTypes()
            .Where(IsWebhookEvent)
            .ToArray();
        foreach (var eventType in eventTypes)
            add.MakeGenericMethod(eventType).Invoke(registry, null);

        return registry;
    }

    /// <summary>
    /// Finds the reader of an event
    /// </summary>
    /// <param name="channel">Platform that sent the event</param>
    /// <param name="eventName">Name the platform gives the event</param>
    /// <returns>The reader, or null when the event is not handled</returns>
    public Func<JsonElement, IWebhookEvent?>? Find(
        ContactChannel channel,
        string eventName)
    {
        var found = _readers.TryGetValue((channel, eventName), out var reader);

        return found ? reader : null;
    }

    private void Add<T>() where T : IWebhookEvent<T>
    {
        _readers[(T.Channel, T.EventName)] = root => T.Read(root);
    }

    private static bool IsWebhookEvent(Type type)
    {
        if (type.IsAbstract || type.IsInterface) return false;

        return type
            .GetInterfaces()
            .Any(x => x.IsGenericType
                && x.GetGenericTypeDefinition() == typeof(IWebhookEvent<>)
                && x.GetGenericArguments()[0] == type);
    }
}
