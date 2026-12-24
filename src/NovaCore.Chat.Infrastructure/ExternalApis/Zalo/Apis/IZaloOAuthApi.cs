using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Models;

using Refit;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;

/// <summary>
/// Token API of Zalo, version 4
/// </summary>
public interface IZaloOAuthApi
{
    [Post("/v4/oa/access_token")]
    Task<ZaloTokenAnswer> RefreshAsync(
        [Header(ZaloConstants.SecretKeyHeader)] string secretKey,
        [Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form,
        CancellationToken ct = default);
}
