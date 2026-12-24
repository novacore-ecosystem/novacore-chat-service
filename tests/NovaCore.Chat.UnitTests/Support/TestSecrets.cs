using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;

namespace NovaCore.Chat.UnitTests.Support;

/// <summary>
/// Protector with a fixed key for tests
/// </summary>
public static class TestSecrets
{
    public static readonly ISecretProtector Protector = new KeyRingSecretProtector(new KeyRingSettings
    {
        ActiveKeyId = "test",
        Keys = new Dictionary<string, string>
        {
            ["test"] = Convert.ToBase64String(Enumerable.Repeat((byte)7, 32).ToArray()),
        },
    });
}
