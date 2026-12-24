using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Models;

using Refit;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;

/// <summary>
/// OA APIs of Zalo, version 3.0
/// </summary>
public interface IZaloOaApiV3
{
    [Post("/v3.0/oa/message/cs")]
    Task<ZaloSendAnswer> SendCustomerServiceAsync(
        [Header(ZaloConstants.AccessTokenHeader)] string accessToken,
        [Body] ZaloSendRequest request,
        CancellationToken ct = default);

    [Get("/v3.0/oa/user/detail")]
    Task<ZaloUserDetailAnswer> GetUserDetailAsync(
        [Header(ZaloConstants.AccessTokenHeader)] string accessToken,
        [AliasAs("data")] string data,
        CancellationToken ct = default);
}
