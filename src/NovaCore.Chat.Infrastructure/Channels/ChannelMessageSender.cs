using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Logging;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Domain.Channels;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.Infrastructure.Channels;

/// <summary>
/// Sends customer-service text messages through the account of a messaging platform
/// </summary>
/// <remarks>
/// The access token travels in a header and is never logged. The request body and the raw answer are
/// always logged, so real Zalo behavior can be compared with its docs.
/// Zalo answers 200 even when it refuses a message; the refusal is in the error field of the body.
/// </remarks>
public sealed class ChannelMessageSender(
    IHttpClientFactory httpClientFactory,
    ILogger<ChannelMessageSender> logger) : IChannelMessageSender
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

        var body = JsonSerializer.Serialize(new
        {
            recipient = new { user_id = externalUserId },
            message = new { text },
        });
        using var request = new HttpRequestMessage(HttpMethod.Post, _zaloEndpoint)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("access_token", account.AccessToken);

        logger.LogInformation("Zalo send request to {Endpoint}. Body: {Body}",
            _zaloEndpoint,
            body);
        var client = httpClientFactory.CreateClient(ClientName);
        using var response = await client.SendAsync(request, ct);
        var answer = await response.Content.ReadAsStringAsync(ct);
        logger.LogInformation("Zalo send answer. Status: {Status}. Body: {Body}",
            (int)response.StatusCode,
            answer);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Zalo refused the message with status {(int)response.StatusCode}.");

        var errorCode = ReadErrorCode(answer);
        if (errorCode != 0)
            throw new InvalidOperationException($"Zalo refused the message with error {errorCode}.");
    }

    private static int ReadErrorCode(string answer)
    {
        try
        {
            using var document = JsonDocument.Parse(answer);

            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("error", out var error)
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
