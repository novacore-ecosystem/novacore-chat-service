using NovaCore.Chat.Application.Features.Support.Commands.RateConversation;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed record RateConversationRequest(
    byte Stars,
    string? Comment);

public sealed class RateConversationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/support/conversations/{id:guid}/rating",
                async (
                    [FromRoute] Guid id,
                    [FromBody] RateConversationRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RateConversationCommand(
                        id,
                        request.Stars,
                        request.Comment);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Support")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_RateConversation")
            .WithDisplayName("Rate Conversation API")
            .Produces<ApiResponse<bool>>();
    }
}
