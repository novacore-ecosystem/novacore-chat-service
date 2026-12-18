using NovaCore.Chat.Application.Features.Contacts.Queries.GetContact;

namespace NovaCore.Chat.API.Endpoints.Contacts.Admin;

public sealed class GetContactEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Contact API",
        "",
        "## User story",
        "As a user with the right permission, I can get contact.",
        "",
        "## Notes",
        "- Requires permission `chat-contact:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/contacts/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetContactQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<ContactDto>.Ok(result);
        })
        .WithTags("Contacts (Admin)")
        .RequirePermissions(ChatPermissions.Contact.View)
        .WithSummary("Chat_GetContact")
        .WithDisplayName("Get Contact API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ContactDto>>();
    }
}
