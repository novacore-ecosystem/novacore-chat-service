using NovaCore.Chat.Application.Features.Setup.Commands.UpdateReasonSuggestion;

namespace NovaCore.Chat.API.Endpoints.ReasonSuggestions.Admin;

public sealed record UpdateReasonSuggestionRequest(
    int SortOrder,
    bool IsActive,
    Dictionary<string, string> Texts);

public sealed class UpdateReasonSuggestionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Reason Suggestion API",
        "",
        "## User story",
        "As a support administrator, I change a reason suggestion's texts, order or active state.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/reason-suggestions/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateReasonSuggestionRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateReasonSuggestionCommand(
                id,
                request.SortOrder,
                request.IsActive,
                request.Texts);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ReasonSuggestions (Admin)")
        .RequirePermissions(ChatPermissions.Setup.Manage)
        .WithSummary("Chat_UpdateReasonSuggestion")
        .WithDisplayName("Update Reason Suggestion API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
