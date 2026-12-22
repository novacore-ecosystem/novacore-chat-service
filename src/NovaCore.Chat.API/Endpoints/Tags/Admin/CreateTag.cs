using NovaCore.Chat.Application.Features.Setup.Commands.CreateTag;

namespace NovaCore.Chat.API.Endpoints.Tags.Admin;

public sealed record CreateTagRequest(
    string Code,
    string Name,
    string? Color,
    int SortOrder);

public sealed class CreateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tag API",
        "",
        "## User story",
        "As a support administrator, I create a label for support conversations.",
        "",
        "## Notes",
        "- Requires permission `chat-service:setups:manage`.",
        "- `code` is unique (409 when used). `color` is a display color.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tags", async (
            [FromBody] CreateTagRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTagCommand(
                request.Code,
                request.Name,
                request.Color,
                request.SortOrder);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ChatPermissions.Setup.Manage)
        .WithSummary("Chat_CreateTag")
        .WithDisplayName("Create Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
