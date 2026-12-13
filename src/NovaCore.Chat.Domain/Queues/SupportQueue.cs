namespace NovaCore.Chat.Domain.Queues;

public sealed class SupportQueue : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest description.</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>Stable key callers use.</summary>
    public Code Code { get; private set; } = null!;
    /// <summary>Name shown to people.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the queue serves.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Whether new conversations can join.</summary>
    public bool IsActive { get; private set; }
    /// <summary>Whether it takes conversations that name no queue.</summary>
    public bool IsDefault { get; private set; }
    /// <summary>Order in lists.</summary>
    public int SortOrder { get; private set; }

    private SupportQueue()
    {
    }

    /// <summary>
    /// Creates an active queue.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <returns>The queue</returns>
    public static SupportQueue Create(
        Code code,
        string name,
        string? description,
        int sortOrder = 0)
    {
        var queue = new SupportQueue
        {
            Id = Guid.CreateVersion7(),
            Code = code,
            IsActive = true,
        };
        queue.Update(
            name,
            description,
            sortOrder);

        return queue;
    }

    /// <summary>
    /// Changes the labels and order.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Order in lists</param>
    public void Update(
        string name,
        string? description,
        int sortOrder)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Description = Guard.Optional(
            description,
            MaxDescriptionLength,
            "Description");
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Lets new conversations join.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Keeps new conversations out.
    /// </summary>
    public void Deactivate()
    {
        if (IsDefault)
            throw ExceptionFactory.InvalidState("Choose another default queue first.");

        IsActive = false;
    }

    /// <summary>
    /// Makes it the queue used when none is named.
    /// </summary>
    public void MakeDefault()
    {
        if (!IsActive)
            throw ExceptionFactory.InvalidState("An inactive queue cannot be the default.");

        IsDefault = true;
    }

    /// <summary>
    /// Stops being the default.
    /// </summary>
    public void ClearDefault() => IsDefault = false;
}
