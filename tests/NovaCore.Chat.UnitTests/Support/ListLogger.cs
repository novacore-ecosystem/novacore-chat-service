using Microsoft.Extensions.Logging;

namespace NovaCore.Chat.UnitTests.Support;

/// <summary>
/// Logger that keeps what it is given so a test can read it
/// </summary>
/// <typeparam name="T">Category of the logger</typeparam>
public sealed class ListLogger<T> : ILogger<T>
{
    /// <summary>Level and formatted text of each entry</summary>
    public List<(LogLevel Level, string Message)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        Entries.Add((logLevel, formatter(state, exception)));
    }
}
