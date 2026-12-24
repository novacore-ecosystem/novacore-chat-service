using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;

namespace NovaCore.Chat.Application.Webhooks.Zalo.ReceiveZaloWebhook;

/// <summary>
/// Classifies what Zalo sent, checks who sent it and publishes the event for its own handler
/// </summary>
/// <remarks>
/// Returns false only when the account is unknown or the signature is wrong.
/// Events that are not handled return true, so Zalo does not treat them as failures.
/// </remarks>
public sealed class ReceiveZaloWebhookHandler(
    WebhookEventRegistry registry,
    IChannelAccountReadService accountReadService,
    IChannelSignatureVerifier verifier,
    IPublisher publisher) : ICommandHandler<ReceiveZaloWebhookCommand, bool>
{
    public async Task<bool> Handle(
        ReceiveZaloWebhookCommand request,
        CancellationToken ct = default)
    {
        using var document = ZaloPayload.TryParse(request.Body);
        if (document is null) return true;

        var root = document.RootElement;
        var eventName = ZaloPayload.Read(root, "event_name");
        var reader = registry.Find(ContactChannel.Zalo, eventName);
        if (reader is null) return true;

        var webhookEvent = reader(root);
        if (webhookEvent is null) return true;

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
        if (!isTrusted) return false;

        await publisher.Publish(webhookEvent, ct);

        return true;
    }
}
