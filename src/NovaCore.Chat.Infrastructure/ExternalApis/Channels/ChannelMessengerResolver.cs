using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Channels;

/// <summary>
/// Finds the adapter of a channel among the registered ones
/// </summary>
public sealed class ChannelMessengerResolver(IEnumerable<IChannelMessenger> messengers)
{
    private readonly Dictionary<ContactChannel, IChannelMessenger> _messengers = messengers
        .ToDictionary(m => m.Channel);

    /// <summary>
    /// Gets the adapter of a channel
    /// </summary>
    /// <param name="channel">Channel</param>
    /// <returns>The adapter</returns>
    public IChannelMessenger Resolve(ContactChannel channel)
    {
        return _messengers.GetValueOrDefault(channel)
            ?? throw new NotSupportedException($"Channel {channel} has no adapter.");
    }
}
