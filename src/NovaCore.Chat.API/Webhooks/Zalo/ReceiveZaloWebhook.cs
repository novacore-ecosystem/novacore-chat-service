using NovaCore.Chat.Application.Webhooks.Zalo.ReceiveZaloWebhook;

namespace NovaCore.Chat.API.Webhooks.Zalo;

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
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            using var reader = new StreamReader(httpRequest.Body);
            var body = await reader.ReadToEndAsync(ct);
            var signature = httpRequest.Headers["X-ZEvent-Signature"].ToString();

            var command = new ReceiveZaloWebhookCommand(body, signature);
            var isAccepted = await sender.Send(command, ct);

            return isAccepted ? Results.Ok() : Results.Unauthorized();
        })
        .WithTags("Webhooks (Zalo)")
        .AllowAnonymous()
        .WithSummary("Chat_ReceiveZaloWebhook")
        .WithDisplayName("Receive Zalo Webhook API")
        .WithDescription(API_DESC.JoinToString("\n"));
    }
}
