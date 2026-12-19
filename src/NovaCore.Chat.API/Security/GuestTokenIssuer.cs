using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Chat.Application.Abstractions.Security;
using NovaCore.Chat.Application.Abstractions.Tenancy;

namespace NovaCore.Chat.API.Security;

/// <summary>
/// Signs guest tokens with a key and audience that only chat accepts
/// </summary>
public sealed class GuestTokenIssuer(
    IOptions<GuestTokenSettings> options,
    ITenantContext tenantContext) : IGuestTokenIssuer
{
    public GuestToken Issue(
        Guid contactId,
        string displayName)
    {
        var settings = options.Value;
        var expiresAt = DateTime.UtcNow.Add(settings.Lifetime);
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(settings.SecretKey));
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(Claims(contactId, displayName)),
            SigningCredentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256),
        };
        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new GuestToken(token, expiresAt);
    }

    /// <summary>
    /// Lists what a guest token says about its holder
    /// </summary>
    /// <param name="contactId">Contact id</param>
    /// <param name="displayName">Display name</param>
    /// <returns>A collection of claims</returns>
    private IEnumerable<Claim> Claims(
        Guid contactId,
        string displayName)
    {
        yield return new Claim(
            JwtRegisteredClaimNames.Sub,
            contactId.ToString());
        yield return new Claim(JwtRegisteredClaimNames.Name, displayName);
        yield return new Claim(AuthSchemes.GuestClaim, "true");
        if (tenantContext.TenantId is { } tenantId)
            yield return new Claim(AppClaimTypes.TenantId, tenantId.ToString());
    }
}
