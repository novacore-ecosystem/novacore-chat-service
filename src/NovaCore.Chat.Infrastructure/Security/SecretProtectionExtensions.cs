using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;

namespace NovaCore.Chat.Infrastructure.Security;

public static class SecretProtectionExtensions
{
    private const string _section = "Encryption";

    /// <summary>
    /// Registers the protector that encrypts stored secrets with keys from the vault
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    /// <remarks>
    /// Fails at startup when the keys are missing or invalid, so secrets are never stored in clear text
    /// </remarks>
    public static IServiceCollection AddSecretProtection(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(_section)
            .Get<KeyRingSettings>() ?? new();
        var isMissing = string.IsNullOrWhiteSpace(settings.ActiveKeyId) || settings.Keys.Count == 0;
        if (isMissing)
            throw new InvalidOperationException("Encryption:ActiveKeyId and Encryption:Keys:<id> (base64 256-bit key) must be set; keep them in the vault.");

        services.AddSingleton<ISecretProtector>(new KeyRingSecretProtector(settings));

        return services;
    }
}
