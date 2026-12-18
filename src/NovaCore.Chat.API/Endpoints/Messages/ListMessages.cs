using NovaCore.Chat.Application.Features.Messages.Queries.ListMessages;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class ListMessagesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Messages API",
        "",
        "## User story",
        "As a user with the right permission, I can list messages.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/conversations/{id:guid}/messages", async (
            [FromRoute] Guid id,
            [FromQuery] long? beforeSequence,
            [FromQuery] long? afterSequence,
            [FromQuery] int? limit,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListMessagesQuery(
                id,
                beforeSequence,
                afterSequence,
                limit ?? 50);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<MessageDto>>.Ok(result);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_ListMessages")
        .WithDisplayName("List Messages API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<MessageDto>>>();
    }
}
