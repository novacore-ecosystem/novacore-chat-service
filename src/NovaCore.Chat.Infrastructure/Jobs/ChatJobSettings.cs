namespace NovaCore.Chat.Infrastructure.Jobs;

public sealed class ChatJobSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Jobs";

    /// <summary>Whether transfer invitations expire on their own.</summary>
    public bool Enabled { get; set; } = true;
}
