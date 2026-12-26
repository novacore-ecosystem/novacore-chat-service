using NovaCore.BuildingBlock.SharedKernel.Security;
using NovaCore.Chat.Application.Features.Support.Commands.LinkGuestContact;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed record LinkGuestContactRequest([Sensitive(visibleTail: 4)] string GuestToken);

public sealed class LinkGuestContactEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Link Guest Contact API",
        "",
        "## User story",
        "As a customer who signed in after chatting as a guest, I keep that chat history under my account.",
        "",
        "## Notes",
        "- Requires a signed-in user; a guest token as caller returns 403.",
        "- `guestToken` is the access token of the guest session; the caller proves it owns that guest.",
        "- Conversations stay Support conversations and never turn into Direct ones.",
        "- Declining the link needs no call: keep or drop the guest session on the client.",
        "- An account that already has a contact returns 409; merging histories is not supported yet.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/support/guest-link", async (
            [FromBody] LinkGuestContactRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new LinkGuestContactCommand(request.GuestToken);
            var contactId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(contactId);
        })
        .WithTags("Support")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_LinkGuestContact")
        .WithDisplayName("Link Guest Contact API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
