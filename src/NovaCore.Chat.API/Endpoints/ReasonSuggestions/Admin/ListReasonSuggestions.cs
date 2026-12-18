using NovaCore.Chat.Application.Features.Setup.Queries.ListReasonSuggestions;

namespace NovaCore.Chat.API.Endpoints.ReasonSuggestions.Admin;

public sealed class ListReasonSuggestionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Reason Suggestions API",
        "",
        "## User story",
        "As a user with the right permission, I can list reason suggestions.",
        "",
        "## Notes",
        "- Requires permission `chat-setup:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/reason-suggestions", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListReasonSuggestionsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<ReasonSuggestionDto>>.Ok(result);
        })
        .WithTags("ReasonSuggestions (Admin)")
        .RequirePermissions(ChatPermissions.Setup.View)
        .WithSummary("Chat_ListReasonSuggestions")
        .WithDisplayName("List Reason Suggestions API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<ReasonSuggestionDto>>>();
    }
}
