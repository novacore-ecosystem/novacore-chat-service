namespace NovaCore.Chat.Application.Abstractions.Realtime;

public interface IChatNotifier
{
    /// <summary>
    /// Pushes an event to the connections of people.
    /// </summary>
    /// <param name="participantIds">People</param>
    /// <param name="eventName">Event</param>
    /// <param name="payload">Data</param>
    Task NotifyAsync(
        IReadOnlyCollection<Guid> participantIds,
        string eventName,
        object payload,
        CancellationToken ct = default);

    /// <summary>
    /// Pushes an event to every connected support staff member.
    /// </summary>
    /// <param name="eventName">Event</param>
    /// <param name="payload">Data</param>
    Task NotifyStaffAsync(
        string eventName,
        object payload,
        CancellationToken ct = default);
}
