using NovaCore.Chat.Application.Features.Setup.Commands.CreateReasonSuggestion;

namespace NovaCore.Chat.API.Endpoints.ReasonSuggestions.Admin;

public sealed record CreateReasonSuggestionRequest(
    string Code,
    int SortOrder,
    Dictionary<string, string> Texts);

public sealed class CreateReasonSuggestionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Reason Suggestion API",
        "",
        "## User story",
        "As a support administrator, I add a suggested reason customers can pick when asking for help.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:manage`.",
        "- `texts` is keyed by language code. `code` is unique (409 when used).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/reason-suggestions", async (
            [FromBody] CreateReasonSuggestionRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateReasonSuggestionCommand(
                request.Code,
                request.SortOrder,
                request.Texts);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("ReasonSuggestions (Admin)")
        .RequirePermissions(ChatPermissions.Setup.Manage)
        .WithSummary("Chat_CreateReasonSuggestion")
        .WithDisplayName("Create Reason Suggestion API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
