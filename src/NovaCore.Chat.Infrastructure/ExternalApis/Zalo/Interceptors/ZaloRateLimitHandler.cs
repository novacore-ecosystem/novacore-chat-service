using System.Text.Json;

using Microsoft.Extensions.Logging;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Interceptors;

/// <summary>
/// Repeats a call that Zalo refused because of the rate limit
/// </summary>
/// <remarks>
/// Zalo answers 200 with error -32 in the body. Waits grow by doubling and stop after the configured retries
/// </remarks>
public sealed class ZaloRateLimitHandler(
    ZaloOptions options,
    ILogger<ZaloRateLimitHandler> logger) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var delay = options.RateLimitDelay;
        var response = await base.SendAsync(request, ct);

        for (var attempt = 1; attempt <= options.RateLimitRetries; attempt++)
        {
            var isLimited = await IsRateLimitedAsync(response, ct);
            if (!isLimited) break;

            logger.LogWarning("Zalo rate limit reached, retry {Attempt} after {Delay}",
                attempt,
                delay);
            response.Dispose();
            await Task.Delay(delay, ct);
            delay *= 2;

            using var copy = await CloneAsync(request, ct);
            response = await base.SendAsync(copy, ct);
        }

        return response;
    }

    private static async Task<bool> IsRateLimitedAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        await response.Content.LoadIntoBufferAsync(ct);
        var text = await response.Content.ReadAsStringAsync(ct);

        try
        {
            using var document = JsonDocument.Parse(text);

            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("error", out var error)
                && error.TryGetInt32(out var code)
                && code == ZaloErrorCodes.RateLimited;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static async Task<HttpRequestMessage> CloneAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var copy = new HttpRequestMessage(request.Method, request.RequestUri);
        foreach (var header in request.Headers)
            copy.Headers.TryAddWithoutValidation(header.Key, header.Value);

        if (request.Content is not null)
        {
            var body = await request.Content.ReadAsByteArrayAsync(ct);
            copy.Content = new ByteArrayContent(body);
            foreach (var header in request.Content.Headers)
                copy.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return copy;
    }
}
