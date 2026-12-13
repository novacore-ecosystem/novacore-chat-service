using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Setup.Queries.ListReasonSuggestions;

namespace NovaCore.Chat.API.Endpoints.ReasonSuggestions;

public sealed class ListReasonSuggestionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/reason-suggestions", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListReasonSuggestionsQuery(ActiveOnly: false);
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<ReasonSuggestionDto>>.Ok(result);
        })
        .WithTags("ReasonSuggestions")
        .RequirePermissions(ChatPermissions.Setup.View)
        .WithSummary("Chat_ListReasonSuggestions")
        .WithDisplayName("List Reason Suggestions API")
        .Produces<ApiResponse<IReadOnlyList<ReasonSuggestionDto>>>();
    }
}
