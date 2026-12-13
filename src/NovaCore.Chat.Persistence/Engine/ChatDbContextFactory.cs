using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.Chat.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools.
/// </summary>
public sealed class ChatDbContextFactory : IDesignTimeDbContextFactory<ChatDbContext>
{
    /// <summary>
    /// Creates a context without the application host.
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public ChatDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=chat";

        var options = new DbContextOptionsBuilder<ChatDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new ChatDbContext(options);
    }
}
