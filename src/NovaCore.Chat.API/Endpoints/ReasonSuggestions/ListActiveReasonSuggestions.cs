using NovaCore.Chat.Application.Features.Setup.Queries.ListReasonSuggestions;

namespace NovaCore.Chat.API.Endpoints.ReasonSuggestions;

public sealed class ListActiveReasonSuggestionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Active Reason Suggestions API",
        "",
        "## User story",
        "As a user with the right permission, I can list active reason suggestions.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/reason-suggestions/active", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListReasonSuggestionsQuery(ActiveOnly: true);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<ReasonSuggestionDto>>.Ok(result);
        })
        .WithTags("ReasonSuggestions")
        .AllowAnonymous()
        .WithSummary("Chat_ListActiveReasonSuggestions")
        .WithDisplayName("List Active Reason Suggestions API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<ReasonSuggestionDto>>>();
    }
}
