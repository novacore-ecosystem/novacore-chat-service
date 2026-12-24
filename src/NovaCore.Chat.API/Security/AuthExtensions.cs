using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NovaCore.Chat.Application.Abstractions.Security;

namespace NovaCore.Chat.API.Security;

internal static class AuthExtensions
{
    /// <summary>
    /// Validates user and guest tokens; endpoints admit users only unless they ask for participants
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddTokenAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(
                HasSigningSettings,
                "Jwt needs SecretKey of at least 32 characters, Issuer and Audience.")
            .ValidateOnStart();
        services
            .AddOptions<GuestTokenSettings>()
            .Bind(configuration.GetSection(GuestTokenSettings.Section))
            .Validate(
                HasSigningSettings,
                "GuestToken needs SecretKey of at least 32 characters, Issuer, Audience and a positive Lifetime.")
            .Validate<IOptions<JwtSettings>>(
                IsApartFromUserTokens,
                "GuestToken needs its own SecretKey and Audience, different from Jwt.")
            .ValidateOnStart();

        services
            .AddAuthentication(AuthSchemes.Any)
            .AddPolicyScheme(
                AuthSchemes.Any,
                AuthSchemes.Any,
                _ => { })
            .AddJwtBearer(AuthSchemes.User)
            .AddJwtBearer(AuthSchemes.Guest);

        services.AddSchemeSelection();
        services.AddUserTokens();
        services.AddGuestTokens();
        services.AddParticipantPolicies();

        services.AddScoped<IChatActor, ChatActor>();
        services.AddScoped<IGuestTokenIssuer, GuestTokenIssuer>();
        services.AddScoped<IGuestTokenReader, GuestTokenReader>();

        return services;
    }

    /// <summary>
    /// Lets the token of a request pick the scheme that validates it
    /// </summary>
    /// <param name="services">Services</param>
    private static void AddSchemeSelection(this IServiceCollection services)
    {
        services
            .AddOptions<Microsoft.AspNetCore.Authentication.PolicySchemeOptions>(AuthSchemes.Any)
            .Configure<IOptions<GuestTokenSettings>>((scheme, guest) => scheme.ForwardDefaultSelector = context =>
            {
                var token = TokenSelector.ReadToken(
                    context.Request,
                    ChatHub.Path);

                return TokenSelector.SelectScheme(token, guest.Value.Audience);
            });
    }

    /// <summary>
    /// Sets what user tokens must carry
    /// </summary>
    /// <param name="services">Services</param>
    private static void AddUserTokens(this IServiceCollection services)
    {
        services
            .AddOptions<JwtBearerOptions>(AuthSchemes.User)
            .Configure<IOptions<JwtSettings>>((bearer, jwt) =>
            {
                var settings = jwt.Value;
                bearer.Validate(
                    settings.SecretKey,
                    settings.Issuer,
                    settings.Audience);
            });
    }

    /// <summary>
    /// Sets what guest tokens must carry
    /// </summary>
    /// <param name="services">Services</param>
    private static void AddGuestTokens(this IServiceCollection services)
    {
        services
            .AddOptions<JwtBearerOptions>(AuthSchemes.Guest)
            .Configure<IOptions<GuestTokenSettings>>((bearer, guest) =>
            {
                var settings = guest.Value;
                bearer.Validate(
                    settings.SecretKey,
                    settings.Issuer,
                    settings.Audience);
            });
    }

    /// <summary>
    /// Sets what a scheme accepts
    /// </summary>
    /// <param name="bearer">Scheme options</param>
    /// <param name="secretKey">Signing key</param>
    /// <param name="issuer">Issuer</param>
    /// <param name="audience">Audience</param>
    private static void Validate(
        this JwtBearerOptions bearer,
        string secretKey,
        string issuer,
        string audience)
    {
        bearer.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey));
        bearer.TokenValidationParameters.ValidIssuer = issuer;
        bearer.TokenValidationParameters.ValidAudience = audience;
        bearer.TokenValidationParameters.ValidateIssuerSigningKey = true;
        bearer.TokenValidationParameters.ClockSkew = TimeSpan.Zero;
        bearer.Events = new JwtBearerEvents
        {
            OnMessageReceived = ReadHubToken,
        };
    }

    /// <summary>
    /// Takes the token from the header or the live connection query
    /// </summary>
    /// <param name="context">Context</param>
    /// <returns>A completed task</returns>
    private static Task ReadHubToken(MessageReceivedContext context)
    {
        context.Token = TokenSelector.ReadToken(context.Request, ChatHub.Path);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Keeps guests out of everything that does not name the participant policy
    /// </summary>
    /// <param name="services">Service collection</param>
    private static void AddParticipantPolicies(this IServiceCollection services)
    {
        var usersOnly = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireAssertion(context => !context.User.HasClaim(x => x.Type == AuthSchemes.GuestClaim))
            .Build();

        services
            .AddAuthorizationBuilder()
            .SetDefaultPolicy(usersOnly)
            .AddPolicy(
                ChatHub.PolicyName,
                policy => policy.RequireAuthenticatedUser());
    }

    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when complete</returns>
    private static bool HasSigningSettings(JwtSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience);
    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when complete</returns>
    private static bool HasSigningSettings(GuestTokenSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience)
            && settings.Lifetime > TimeSpan.Zero;

    /// <summary>
    /// Whether guest tokens cannot be mistaken for user tokens
    /// </summary>
    /// <param name="guest">Guest</param>
    /// <param name="user">User</param>
    /// <returns>True when apart</returns>
    private static bool IsApartFromUserTokens(
        GuestTokenSettings guest,
        IOptions<JwtSettings> user)
        => guest.SecretKey != user.Value.SecretKey
            && guest.Audience != user.Value.Audience;
}
