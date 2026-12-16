using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Messages.Queries.ListMessages;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class ListMessagesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/conversations/{id:guid}/messages",
                async (
                    [FromRoute] Guid id,
                    [FromQuery] long? beforeSequence,
                    [FromQuery] long? afterSequence,
                    [FromQuery] int? limit,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListMessagesQuery(
                        id,
                        beforeSequence,
                        afterSequence,
                        limit ?? 50);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<MessageDto>>.Ok(result);
                })
            .WithTags("Messages")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_ListMessages")
            .WithDisplayName("List Messages API")
            .Produces<ApiResponse<IReadOnlyList<MessageDto>>>();
    }
}
