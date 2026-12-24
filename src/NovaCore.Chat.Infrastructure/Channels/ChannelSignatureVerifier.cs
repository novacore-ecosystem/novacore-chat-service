using System.Security.Cryptography;
using System.Text;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Channels;

namespace NovaCore.Chat.Infrastructure.Channels;

/// <summary>
/// Checks the signature of events sent by a messaging platform
/// </summary>
/// <remarks>
/// Zalo signs sha256 of app id, body, timestamp and secret key, sent as lowercase hex, optionally prefixed with "mac="
/// </remarks>
public sealed class ChannelSignatureVerifier : IChannelSignatureVerifier
{
    private const string _prefix = "mac=";

    public bool IsValid(
        ChannelAccount account,
        string body,
        string timestamp,
        string signature)
    {
        var text = $"{account.AppId}{body}{timestamp}{account.SecretKey}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        var expected = Convert.ToHexString(hash).ToLowerInvariant();

        var given = signature.Trim();
        if (given.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase))
            given = given[_prefix.Length..];

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(given.ToLowerInvariant()));
    }
}
