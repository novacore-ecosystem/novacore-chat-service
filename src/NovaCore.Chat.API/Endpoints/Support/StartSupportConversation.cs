using NovaCore.Chat.Application.Features.Support.Commands.StartSupportConversation;
using NovaCore.Chat.Domain.Messages.ValueObjects;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Support;

public sealed record StartSupportConversationRequest(
    string? QueueCode,
    string? Reason,
    MessageDraft? Message);

public sealed class StartSupportConversationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/support/conversations",
                async (
                    [FromBody] StartSupportConversationRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new StartSupportConversationCommand(
                        request.QueueCode,
                        request.Reason,
                        request.Message);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Support")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_StartSupportConversation")
            .WithDisplayName("Start Support Conversation API")
            .Produces<ApiResponse<Guid>>();
    }
}
