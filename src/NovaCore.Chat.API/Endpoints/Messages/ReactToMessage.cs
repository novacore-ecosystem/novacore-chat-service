using NovaCore.Chat.Application.Features.Messages.Commands.ReactToMessage;
using NovaCore.Chat.Domain.Messages.Enums;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed record ReactToMessageRequest(ReactionType Type);

public sealed class ReactToMessageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# React To Message API",
        "",
        "## User story",
        "As a member, I react to a message.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
        "- One reaction per person; reacting again replaces the previous one.",
        "",
        "## Values",
        "- `type`: `Like` | `Love` | `Care` | `Haha` | `Wow` | `Sad` | `Angry`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/messages/{id:guid}/reaction", async (
            [FromRoute] Guid id,
            [FromBody] ReactToMessageRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ReactToMessageCommand(id, request.Type);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Messages")
        .RequireAuthorization(ChatHub.PolicyName)
        .WithSummary("Chat_ReactToMessage")
        .WithDisplayName("React To Message API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
