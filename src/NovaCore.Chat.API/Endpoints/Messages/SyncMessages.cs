using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Features.Messages.Queries.SyncMessages;
using NovaCore.Chat.Infrastructure.Realtime;

namespace NovaCore.Chat.API.Endpoints.Messages;

public sealed class SyncMessagesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/messages/sync",
                async (
                    [FromQuery] DateTime since,
                    [FromQuery] int? limit,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new SyncMessagesQuery(
                        since.ToUniversalTime(),
                        limit ?? 200);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<SyncDto>.Ok(result);
                })
            .WithTags("Messages")
            .RequireAuthorization(ChatHub.PolicyName)
            .WithSummary("Chat_SyncMessages")
            .WithDisplayName("Sync Messages API")
            .Produces<ApiResponse<SyncDto>>();
    }
}
