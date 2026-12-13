namespace NovaCore.Chat.Application.Abstractions.Persistence.Configuration;

public interface ISupportSetupWriteService
{
    /// <summary>
    /// Saves a new queue.
    /// </summary>
    /// <param name="queue">Queue</param>
    Task AddQueueAsync(
        SupportQueue queue,
        CancellationToken ct = default);

    /// <summary>
    /// Changes a queue.
    /// </summary>
    /// <param name="id">Queue id</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <param name="isActive">Is active</param>
    Task UpdateQueueAsync(
        Guid id,
        string name,
        string? description,
        int sortOrder,
        bool isActive,
        CancellationToken ct = default);

    /// <summary>
    /// Moves the default mark to a queue.
    /// </summary>
    /// <param name="id">Queue id</param>
    Task MakeDefaultQueueAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Saves a new label.
    /// </summary>
    /// <param name="tag">Label</param>
    Task AddTagAsync(
        Tag tag,
        CancellationToken ct = default);

    /// <summary>
    /// Changes a label.
    /// </summary>
    /// <param name="id">Label id</param>
    /// <param name="name">Name</param>
    /// <param name="color">Color</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <param name="isActive">Is active</param>
    Task UpdateTagAsync(
        Guid id,
        string name,
        string? color,
        int sortOrder,
        bool isActive,
        CancellationToken ct = default);

    /// <summary>
    /// Saves a new reason suggestion.
    /// </summary>
    /// <param name="suggestion">Suggestion</param>
    Task AddReasonSuggestionAsync(
        ReasonSuggestion suggestion,
        CancellationToken ct = default);

    /// <summary>
    /// Changes a reason suggestion.
    /// </summary>
    /// <param name="id">Suggestion id</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <param name="isActive">Is active</param>
    /// <param name="texts">Text per language</param>
    Task UpdateReasonSuggestionAsync(
        Guid id,
        int sortOrder,
        bool isActive,
        IReadOnlyDictionary<string, string> texts,
        CancellationToken ct = default);
}
