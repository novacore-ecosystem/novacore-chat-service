using NovaCore.Chat.Application.Abstractions.Channels;
using NovaCore.Chat.Application.Abstractions.Persistence.Channels;
using NovaCore.Chat.Application.Features.Channels.Commands.ReceiveChannelMessage;
using NovaCore.Chat.Application.Features.Webhooks.Zalo;
using NovaCore.Chat.Domain.Contacts;

namespace NovaCore.Chat.API.Endpoints.Webhooks.Zalo;

public sealed class ReceiveZaloWebhookEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Receive Zalo Webhook API",
        "",
        "## User story",
        "As a customer, I write to the Zalo Official Account of the tenant and staff see it in the support queue.",
        "",
        "## Notes",
        "- Called by Zalo, not by browsers. Anonymous, but every event must carry a valid signature (`X-ZEvent-Signature`).",
        "- The tenant is the last segment of the URL (`/webhooks/zalo/{tenant}`, an id or key), because Zalo cannot send headers. Register this URL in the Zalo app.",
        "- Only text messages of customers are handled; other events answer 200 and are ignored.",
        "- An unknown account or a bad signature answers 401.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/webhooks/zalo/{tenant}", async (
            [FromRoute] string tenant,
            HttpRequest httpRequest,
            [FromServices] IChannelAccountReadService accountReadService,
            [FromServices] IChannelSignatureVerifier verifier,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            using var reader = new StreamReader(httpRequest.Body);
            var body = await reader.ReadToEndAsync(ct);

            var zaloEvent = ZaloTextEvent.Parse(body);
            if (zaloEvent is null) return Results.Ok();

            var account = await accountReadService.FindActiveAsync(
                ContactChannel.Zalo,
                zaloEvent.AccountId,
                ct);
            var signature = httpRequest.Headers["X-ZEvent-Signature"].ToString();
            var isTrusted = account is not null
                && verifier.IsValid(
                    account,
                    body,
                    zaloEvent.Timestamp,
                    signature);
            if (!isTrusted) return Results.Unauthorized();

            var command = new ReceiveChannelMessageCommand(
                ContactChannel.Zalo,
                zaloEvent.AccountId,
                zaloEvent.SenderId,
                zaloEvent.SenderName,
                zaloEvent.MessageId,
                zaloEvent.Text);
            await sender.Send(command, ct);

            return Results.Ok();
        })
        .WithTags("Webhooks (Zalo)")
        .AllowAnonymous()
        .WithSummary("Chat_ReceiveZaloWebhook")
        .WithDisplayName("Receive Zalo Webhook API")
        .WithDescription(API_DESC.JoinToString("\n"));
    }
}
