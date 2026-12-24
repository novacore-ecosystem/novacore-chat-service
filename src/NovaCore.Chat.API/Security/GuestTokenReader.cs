using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Chat.Application.Abstractions.Security;
using NovaCore.Chat.Application.Abstractions.Tenancy;

namespace NovaCore.Chat.API.Security;

/// <summary>
/// Validates guest tokens with the same key, issuer and audience they were signed with
/// </summary>
public sealed class GuestTokenReader(
    IOptions<GuestTokenSettings> options,
    ITenantContext tenantContext) : IGuestTokenReader
{
    public async Task<Guid?> ReadContactIdAsync(
        string accessToken,
        CancellationToken ct = default)
    {
        var settings = options.Value;
        var parameters = new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(settings.SecretKey)),
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero,
        };
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(accessToken, parameters);
        if (!result.IsValid) return null;

        var isGuest = result.Claims.ContainsKey(AuthSchemes.GuestClaim);
        var tokenTenant = result.Claims.TryGetValue(AppClaimTypes.TenantId, out var tenant)
            ? tenant?.ToString()
            : null;
        var isOtherTenant = tokenTenant != tenantContext.TenantId?.ToString();
        if (!isGuest || isOtherTenant) return null;

        var subject = result.Claims.TryGetValue(JwtRegisteredClaimNames.Sub, out var sub)
            ? sub?.ToString()
            : null;

        return Guid.TryParse(subject, out var contactId) ? contactId : null;
    }
}
