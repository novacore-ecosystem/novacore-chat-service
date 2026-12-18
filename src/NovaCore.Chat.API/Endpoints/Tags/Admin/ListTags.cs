using NovaCore.Chat.Application.Features.Setup.Queries.ListTags;

namespace NovaCore.Chat.API.Endpoints.Tags.Admin;

public sealed class ListTagsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Tags API",
        "",
        "## User story",
        "As a user with the right permission, I can list tags.",
        "",
        "## Notes",
        "- Requires permission `chat-support:serve`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tags", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTagsQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<TagDto>>.Ok(result);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(
                ChatPermissions.Setup.View,
                ChatPermissions.Support.Serve)
        .WithSummary("Chat_ListTags")
        .WithDisplayName("List Tags API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<TagDto>>>();
    }
}
