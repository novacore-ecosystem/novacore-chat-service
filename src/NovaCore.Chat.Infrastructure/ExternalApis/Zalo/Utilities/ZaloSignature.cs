using System.Security.Cryptography;
using System.Text;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Utilities;

/// <summary>
/// Checks the signature of events sent by Zalo
/// </summary>
/// <remarks>
/// Zalo signs sha256 of app id, body, timestamp and secret key, sent as lowercase hex, optionally prefixed with "mac="
/// </remarks>
internal static class ZaloSignature
{
    public static bool IsValid(
        string appId,
        string secretKey,
        string body,
        string timestamp,
        string signature)
    {
        var text = $"{appId}{body}{timestamp}{secretKey}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        var expected = Convert.ToHexString(hash).ToLowerInvariant();

        var given = signature.Trim();
        if (given.StartsWith(ZaloConstants.SignaturePrefix, StringComparison.OrdinalIgnoreCase))
            given = given[ZaloConstants.SignaturePrefix.Length..];

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(given.ToLowerInvariant()));
    }
}
