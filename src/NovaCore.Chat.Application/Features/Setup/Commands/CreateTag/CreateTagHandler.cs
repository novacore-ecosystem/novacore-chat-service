namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateTag;

public sealed class CreateTagHandler(
    ISupportSetupWriteService setupWriteService) : ICommandHandler<CreateTagCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTagCommand request,
        CancellationToken ct = default)
    {
        var code = Code.Create(request.Code);
        var tag = Tag.Create(
            code,
            request.Name,
            request.Color,
            request.SortOrder);
        await setupWriteService.AddTagAsync(tag, ct);

        return tag.Id;
    }
}
