using NovaCore.Chat.Application.Features.Messages.Queries.SyncMessages;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class SyncMessagesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Sync Messages API",
        "",
        "## User story",
        "As a client, I fetch every message I missed across my conversations since a time.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- `since` is a UTC date-time; `limit` caps the result size.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/messages/sync", async (
            [FromQuery] DateTime since,
            [FromQuery] int? limit,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SyncMessagesQuery(
                since.ToUniversalTime(),
                limit ?? 200);
            var result = await sender.Send(query, ct);
            return ApiResponse<SyncDto>.Ok(result);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_SyncMessages")
        .WithDisplayName("Sync Messages API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<SyncDto>>();
    }
}
