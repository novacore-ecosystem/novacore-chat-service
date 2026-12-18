using NovaCore.Chat.Application.Features.Messages.Queries.SyncMessages;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class SyncMessagesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Sync Messages API",
        "",
        "## User story",
        "As a user with the right permission, I can sync messages.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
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
