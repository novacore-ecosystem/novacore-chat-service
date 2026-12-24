using System.Net.Http.Json;
using System.Text.Json;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.Infrastructure.Channels;

/// <summary>
/// Sends customer-service text messages through the account of a messaging platform
/// </summary>
/// <remarks>
/// The access token travels in a header, so neither requests nor errors may be logged with it.
/// Zalo answers 200 even when it refuses a message; the refusal is in the error field of the body.
/// </remarks>
public sealed class ChannelMessageSender(
    IHttpClientFactory httpClientFactory) : IChannelMessageSender
{
    /// <summary>Name of the HTTP client</summary>
    public const string ClientName = "channels";

    private const string _zaloEndpoint = "https://openapi.zalo.me/v3.0/oa/message/cs";

    public async Task SendTextAsync(
        ChannelAccount account,
        string externalUserId,
        string text,
        CancellationToken ct = default)
    {
        if (account.Channel != ContactChannel.Zalo)
            throw new NotSupportedException($"Sending to {account.Channel} is not supported yet.");

        var body = new
        {
            recipient = new { user_id = externalUserId },
            message = new { text },
        };
        using var request = new HttpRequestMessage(HttpMethod.Post, _zaloEndpoint)
        {
            Content = JsonContent.Create(body),
        };
        request.Headers.Add("access_token", account.AccessToken);

        var client = httpClientFactory.CreateClient(ClientName);
        using var response = await client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Zalo refused the message with status {(int)response.StatusCode}.");

        var errorCode = await ReadErrorCodeAsync(response, ct);
        if (errorCode != 0)
            throw new InvalidOperationException($"Zalo refused the message with error {errorCode}.");
    }

    private static async Task<int> ReadErrorCodeAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        try
        {
            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(ct),
                cancellationToken: ct);

            return document.RootElement.TryGetProperty("error", out var error)
                && error.TryGetInt32(out var code)
                ? code
                : 0;
        }
        catch (JsonException)
        {
            return 0;
        }
    }
}
