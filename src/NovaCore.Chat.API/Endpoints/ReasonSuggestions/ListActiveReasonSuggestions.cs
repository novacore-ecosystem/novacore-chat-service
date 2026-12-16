using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Setup.Queries.ListReasonSuggestions;

namespace NovaCore.Chat.API.Endpoints.ReasonSuggestions;

public sealed class ListActiveReasonSuggestionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/reason-suggestions/active",
                async (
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
            .Produces<ApiResponse<IReadOnlyList<ReasonSuggestionDto>>>();
    }
}
