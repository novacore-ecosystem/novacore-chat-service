namespace NovaCore.Chat.Application.Features.Setup.Commands.CreateTag;

public sealed class CreateTagHandler(
    ISupportSetupReadService setupReadService,
    ISupportSetupWriteService setupWriteService) : ICommandHandler<CreateTagCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTagCommand request,
        CancellationToken ct = default)
    {
        var code = TagCode.Create(request.Code);
        var existing = await setupReadService.ListTagsAsync(ct);
        if (existing.Any(x => x.Code.Value == code.Value))
            throw new ConflictException($"The tag code '{code.Value}' is already used.");

        var tag = Tag.Create(
            code,
            request.Name,
            request.Color,
            request.SortOrder);
        await setupWriteService.AddTagAsync(tag, ct);

        return tag.Id;
    }
}
