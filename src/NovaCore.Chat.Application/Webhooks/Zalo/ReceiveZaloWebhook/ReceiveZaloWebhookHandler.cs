using Microsoft.Extensions.Logging;

using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Webhooks.Zalo.ReceiveZaloWebhook;

/// <summary>
/// Classifies what Zalo sent, checks who sent it and publishes the event for its own handler
/// </summary>
/// <remarks>
/// Returns false only when the account is unknown or the signature is wrong.
/// Events that are not handled return true, so Zalo does not treat them as failures.
/// Every body is logged raw before anything is read, so real traffic can be compared with the Zalo docs.
/// </remarks>
public sealed class ReceiveZaloWebhookHandler(
    WebhookEventRegistry registry,
    IChannelAccountReadService accountReadService,
    IChannelSignatureVerifier verifier,
    IPublisher publisher,
    ILogger<ReceiveZaloWebhookHandler> logger) : ICommandHandler<ReceiveZaloWebhookCommand, bool>
{
    public async Task<bool> Handle(
        ReceiveZaloWebhookCommand request,
        CancellationToken ct = default)
    {
        // Raw traffic
        logger.LogInformation("Zalo webhook received. Signature: {Signature}. Body: {Body}",
            request.Signature,
            request.Body);

        using var document = ZaloPayload.TryParse(request.Body);
        if (document is null)
        {
            logger.LogWarning("Zalo webhook ignored: the body is not a JSON object");
            return true;
        }

        var root = document.RootElement;
        var eventName = ZaloPayload.Read(root, "event_name");
        var reader = registry.Find(ContactChannel.Zalo, eventName);
        if (reader is null)
        {
            logger.LogInformation("Zalo webhook ignored: event {EventName} is not handled",
                eventName);
            return true;
        }

        var webhookEvent = reader(root);
        if (webhookEvent is null)
        {
            logger.LogWarning("Zalo webhook ignored: event {EventName} lacks a field its handler needs",
                eventName);
            return true;
        }

        // Sender check
        var account = await accountReadService.FindActiveAsync(
            ContactChannel.Zalo,
            webhookEvent.AccountId,
            ct);
        var isTrusted = account is not null
            && verifier.IsValid(
                account,
                request.Body,
                webhookEvent.Timestamp,
                request.Signature);
        if (!isTrusted)
        {
            var reason = account is null ? "the account is unknown" : "the signature is wrong";
            logger.LogWarning("Zalo webhook refused: event {EventName}, account {AccountId}, {Reason}",
                eventName,
                webhookEvent.AccountId,
                reason);
            return false;
        }

        await publisher.Publish(webhookEvent, ct);

        return true;
    }
}
