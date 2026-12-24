using NovaCore.Chat.Application.Features.Channels;
using NovaCore.Chat.Application.Features.Channels.Queries.ListChannelAccounts;

namespace NovaCore.Chat.API.Endpoints.Channels.Admin;

public sealed class ListChannelAccountsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Channel Accounts API",
        "",
        "## User story",
        "As an admin, I see which messaging accounts are connected.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:view`.",
        "- Secrets and tokens are never returned.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/channels", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListChannelAccountsQuery();
            var accounts = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<ChannelAccountDto>>.Ok(accounts);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(ChatPermissions.Setup.View)
        .WithSummary("Chat_ListChannelAccounts")
        .WithDisplayName("List Channel Accounts API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<ChannelAccountDto>>>();
    }
}
