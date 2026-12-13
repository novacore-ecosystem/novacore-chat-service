using NovaCore.Chat.Application.Abstractions.Persistence.Configuration;
using NovaCore.Chat.Persistence.Contexts.Configuration.Repositories;
using NovaCore.Chat.Persistence.Engine;

namespace NovaCore.Chat.Persistence.Contexts.Configuration.Write;

public sealed class SupportSetupWriteService(
    ISupportQueueRepository queueRepository,
    ITagRepository tagRepository,
    IReasonSuggestionRepository reasonSuggestionRepository,
    ChatDbContext context,
    IUnitOfWork unitOfWork) : ISupportSetupWriteService, IPersistenceService
{
    public async Task AddQueueAsync(
        SupportQueue queue,
        CancellationToken ct = default)
    {
        await queueRepository.AddAsync(queue, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateQueueAsync(
        Guid id,
        string name,
        string? description,
        int sortOrder,
        bool isActive,
        CancellationToken ct = default)
    {
        await queueRepository.UpdateAsync(
            id,
            queue =>
            {
                queue.Update(
                    name,
                    description,
                    sortOrder);
                if (isActive)
                    queue.Activate();
                else
                    queue.Deactivate();
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task MakeDefaultQueueAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                var previous = await context.SupportQueues
                    .Where(x => x.IsDefault && x.Id != id)
                    .ToListAsync(ct);
                foreach (var queue in previous)
                    queue.ClearDefault();

                // Saved first: only one row may hold the mark at any moment
                await unitOfWork.SaveChangesAsync(ct);
                await queueRepository.UpdateAsync(
                    id,
                    queue => queue.MakeDefault(),
                    ct);
            },
            ct: ct);
    }

    public async Task AddTagAsync(
        Tag tag,
        CancellationToken ct = default)
    {
        await tagRepository.AddAsync(tag, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateTagAsync(
        Guid id,
        string name,
        string? color,
        int sortOrder,
        bool isActive,
        CancellationToken ct = default)
    {
        await tagRepository.UpdateAsync(
            id,
            tag => tag.Update(
                name,
                color,
                sortOrder,
                isActive),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task AddReasonSuggestionAsync(
        ReasonSuggestion suggestion,
        CancellationToken ct = default)
    {
        await reasonSuggestionRepository.AddAsync(suggestion, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateReasonSuggestionAsync(
        Guid id,
        int sortOrder,
        bool isActive,
        IReadOnlyDictionary<string, string> texts,
        CancellationToken ct = default)
    {
        await reasonSuggestionRepository.UpdateAsync(
            id,
            query => query.Include(x => x.Texts),
            suggestion =>
            {
                suggestion.Update(sortOrder, isActive);
                suggestion.SetTexts(texts);
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
