using System.Text.Json;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Apis;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Models;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Tokens;
using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Utilities;

using Refit;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Adapter of Zalo: maps NovaCore operations to the OA APIs
/// </summary>
/// <remarks>
/// Each method picks the API version it calls; a new API version changes the call inside the method.
/// Zalo answers 200 even when it refuses a call; the refusal is in the error field of the body.
/// A call refused for its token is repeated once with a renewed token
/// </remarks>
public sealed class ZaloService(
    IZaloOaApiV3 api,
    ZaloTokenProvider tokens,
    ISecretProtector protector) : IZaloService
{
    public ContactChannel Channel => ContactChannel.Zalo;

    public async Task<string?> SendTextAsync(
        ChannelAccount account,
        string externalUserId,
        string text,
        CancellationToken ct = default)
    {
        if (text.Length > ZaloConstants.MaxTextLength)
            throw new ZaloApiException(
                ZaloErrorCodes.ParameterOverLimit,
                $"A Zalo message is limited to {ZaloConstants.MaxTextLength} characters.");

        var request = new ZaloSendRequest(
            new ZaloRecipient(externalUserId),
            new ZaloTextMessage(text));
        var answer = await CallWithTokenAsync(
            account,
            token => api.SendCustomerServiceAsync(
                token,
                request,
                ct),
            ct);

        EnsureSuccess(answer);

        return answer.Data?.MessageId;
    }

    public bool IsValidSignature(
        ChannelAccount account,
        string body,
        string timestamp,
        string signature)
    {
        return ZaloSignature.IsValid(
            account.AppId,
            protector.Unprotect(account.SecretKey),
            body,
            timestamp,
            signature);
    }

    public async Task<ChannelUserProfile?> GetUserProfileAsync(
        ChannelAccount account,
        string externalUserId,
        CancellationToken ct = default)
    {
        var data = JsonSerializer.Serialize(new { user_id = externalUserId });
        var answer = await CallWithTokenAsync(
            account,
            token => api.GetUserDetailAsync(
                token,
                data,
                ct),
            ct);

        EnsureSuccess(answer);
        var detail = answer.Data;
        if (detail is null || string.IsNullOrWhiteSpace(detail.DisplayName)) return null;

        return new ChannelUserProfile(
            detail.UserId ?? externalUserId,
            detail.DisplayName,
            detail.Avatar);
    }

    private async Task<T> CallWithTokenAsync<T>(
        ChannelAccount account,
        Func<string, Task<T>> call,
        CancellationToken ct) where T : ZaloAnswer
    {
        var token = await tokens.GetAccessTokenAsync(account, ct);
        var answer = await CallAsync(() => call(token));

        var isTokenRefused = answer.Error is ZaloErrorCodes.TokenInvalid or ZaloErrorCodes.TokenExpired;
        if (!isTokenRefused) return answer;

        token = await tokens.RenewAsync(
            account.Id,
            token,
            ct);

        return await CallAsync(() => call(token));
    }

    private static async Task<T> CallAsync<T>(Func<Task<T>> call)
    {
        try
        {
            return await call();
        }
        catch (ApiException ex)
        {
            throw new ZaloApiException(
                (int)ex.StatusCode,
                $"Zalo answered with status {(int)ex.StatusCode}.");
        }
    }

    private static void EnsureSuccess(ZaloAnswer answer)
    {
        if (answer.Error == ZaloErrorCodes.Success) return;

        throw new ZaloApiException(
            answer.Error,
            ZaloErrorText.Describe(answer.Error, answer.Message));
    }
}
