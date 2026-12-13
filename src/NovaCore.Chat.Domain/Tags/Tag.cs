namespace NovaCore.Chat.Domain.Tags;

public sealed class Tag : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 100;
    /// <summary>Longest color.</summary>
    public const int MaxColorLength = 20;

    /// <summary>Stable key callers use.</summary>
    public Code Code { get; private set; } = null!;
    /// <summary>Name shown to staff.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Color of the label.</summary>
    public string Color { get; private set; } = string.Empty;
    /// <summary>Whether it can be put on conversations.</summary>
    public bool IsActive { get; private set; }
    /// <summary>Order in lists.</summary>
    public int SortOrder { get; private set; }

    private Tag()
    {
    }

    /// <summary>
    /// Creates an active label.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="color">Color</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <returns>The label</returns>
    public static Tag Create(
        Code code,
        string name,
        string? color,
        int sortOrder = 0)
    {
        var tag = new Tag
        {
            Id = Guid.CreateVersion7(),
            Code = code,
        };
        tag.Update(
            name,
            color,
            sortOrder,
            isActive: true);

        return tag;
    }

    /// <summary>
    /// Changes the label.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="color">Color</param>
    /// <param name="sortOrder">Order in lists</param>
    /// <param name="isActive">Is active</param>
    public void Update(
        string name,
        string? color,
        int sortOrder,
        bool isActive)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Color = Guard.Optional(
            color,
            MaxColorLength,
            "Color");
        SortOrder = sortOrder;
        IsActive = isActive;
    }
}
