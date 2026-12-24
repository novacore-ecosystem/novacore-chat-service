using Microsoft.Extensions.Logging;

using NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Utilities;

namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo.Interceptors;

/// <summary>
/// Logs every request and raw answer of the Zalo APIs
/// </summary>
/// <remarks>
/// Headers are never logged, so the access token stays out of the logs
/// </remarks>
public sealed class ZaloRawLogHandler(ILogger<ZaloRawLogHandler> logger) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(ct);
        body = ZaloLogRedactor.Redact(body);
        logger.LogInformation("Zalo request {Method} {Url}. Body: {Body}",
            request.Method,
            request.RequestUri,
            body);

        var response = await base.SendAsync(request, ct);
        var answer = await response.Content.ReadAsStringAsync(ct);
        answer = ZaloLogRedactor.Redact(answer);
        logger.LogInformation("Zalo answer to {Url}. Status: {Status}. Body: {Body}",
            request.RequestUri,
            (int)response.StatusCode,
            answer);

        return response;
    }
}
