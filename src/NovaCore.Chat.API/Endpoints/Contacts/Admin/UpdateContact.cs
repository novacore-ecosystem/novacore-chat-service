using NovaCore.Chat.Application.Features.Contacts.Commands.UpdateContact;

namespace NovaCore.Chat.API.Endpoints.Contacts.Admin;

public sealed record UpdateContactRequest(
    string DisplayName,
    string? Email,
    string? Phone);

public sealed class UpdateContactEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Contact API",
        "",
        "## User story",
        "As a support agent, I correct a contact's name, email or phone.",
        "",
        "## Notes",
        "- Requires permission `chat-service:contacts:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contacts/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateContactRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateContactCommand(
                id,
                request.DisplayName,
                request.Email,
                request.Phone);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contacts (Admin)")
        .RequirePermissions(ChatPermissions.Contact.Manage)
        .WithSummary("Chat_UpdateContact")
        .WithDisplayName("Update Contact API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
