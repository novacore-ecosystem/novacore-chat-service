namespace NovaCore.Chat.Infrastructure.ExternalApis.Zalo;

/// <summary>
/// Zalo refused or failed a call
/// </summary>
public sealed class ZaloApiException(
    int code,
    string message) : InvalidOperationException(message)
{
    /// <summary>Code of the error field, or the HTTP status when the body had none</summary>
    public int Code { get; } = code;
}
