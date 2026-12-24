using NovaCore.Chat.Application.Features.Support.Queries.GetSupportRecord;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class GetSupportRecordEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Support Record API",
        "",
        "## User story",
        "As a support agent or supervisor, I read the support record of a conversation: assignments, transfers, notes, tags and rating.",
        "",
        "## Notes",
        "- Requires permission `chat-service:supports:view` or `chat-service:supports:serve`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/support/conversations/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetSupportRecordQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<SupportRecordDto>.Ok(result);
        })
        .WithTags("Support (Admin)")
        .RequirePermissions(
                ChatPermissions.Support.View,
                ChatPermissions.Support.Serve)
        .WithSummary("Chat_GetSupportRecord")
        .WithDisplayName("Get Support Record API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<SupportRecordDto>>();
    }
}
