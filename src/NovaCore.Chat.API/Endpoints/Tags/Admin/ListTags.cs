using NovaCore.Chat.Application.Common.Dtos;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.Application.Features.Setup.Queries.ListTags;

namespace NovaCore.Chat.API.Endpoints.Tags.Admin;

public sealed class ListTagsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/tags",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListTagsQuery();
                    var result = await sender.Send(query, ct);
                    return ApiResponse<IReadOnlyList<TagDto>>.Ok(result);
                })
            .WithTags("Tags (Admin)")
            .RequirePermissions(
                ChatPermissions.Setup.View,
                ChatPermissions.Support.Serve)
            .WithSummary("Chat_ListTags")
            .WithDisplayName("List Tags API")
            .Produces<ApiResponse<IReadOnlyList<TagDto>>>();
    }
}
