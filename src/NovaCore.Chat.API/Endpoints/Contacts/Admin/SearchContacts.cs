using NovaCore.Chat.Application.Features.Contacts.Queries.SearchContacts;

namespace NovaCore.Chat.API.Endpoints.Contacts.Admin;

public sealed class SearchContactsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Contacts API",
        "",
        "## User story",
        "As a support agent, I find customer contacts.",
        "",
        "## Notes",
        "- Requires permission `chat-service:contacts:view`.",
        "- `page` starts at 1.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/contacts", async (
            [FromQuery] string? text,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchContactsQuery(
                text,
                page ?? 1,
                pageSize ?? 20);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<ContactDto>>.Ok(result);
        })
        .WithTags("Contacts (Admin)")
        .RequirePermissions(ChatPermissions.Contact.View)
        .WithSummary("Chat_SearchContacts")
        .WithDisplayName("Search Contacts API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<ContactDto>>>();
    }
}
