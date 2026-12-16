using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Support.Queries.GetSupportRecord;

namespace NovaCore.Chat.API.Endpoints.Support.Admin;

public sealed class GetSupportRecordEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/support/conversations/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetSupportRecordQuery(id);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<SupportRecordDto>.Ok(result);
                })
            .WithTags("Support (Admin)")
            .RequirePermissions(
                ChatPermissions.Support.View,
                ChatPermissions.Support.Serve)
            .WithSummary("Chat_GetSupportRecord")
            .WithDisplayName("Get Support Record API")
            .Produces<ApiResponse<SupportRecordDto>>();
    }
}
