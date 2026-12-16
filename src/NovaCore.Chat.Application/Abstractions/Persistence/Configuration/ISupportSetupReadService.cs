namespace NovaCore.Chat.Application.Abstractions.Persistence.Configuration;

public interface ISupportSetupReadService
{
    /// <summary>
    /// Lists the queues in display order
    /// </summary>
    /// <returns>A collection of queues</returns>
    Task<IReadOnlyList<SupportQueue>> ListQueuesAsync(
        CancellationToken ct = default);

    /// <summary>
    /// Lists the labels in display order
    /// </summary>
    /// <returns>A collection of labels</returns>
    Task<IReadOnlyList<Tag>> ListTagsAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists the reason suggestions in display order
    /// </summary>
    /// <returns>A collection of suggestions</returns>
    Task<IReadOnlyList<ReasonSuggestion>> ListReasonSuggestionsAsync(
        CancellationToken ct = default);
}
