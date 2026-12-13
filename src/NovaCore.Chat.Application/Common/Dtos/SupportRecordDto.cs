namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record SupportRecordDto(
    ConversationDto Conversation,
    IReadOnlyList<AssignmentDto> Assignments,
    IReadOnlyList<TransferDto> Transfers,
    IReadOnlyList<NoteDto> Notes,
    IReadOnlyList<Guid> TagIds,
    string RatingComment)
{
    public static SupportRecordDto From(Conversation conversation)
    {
        var assignments = conversation.Assignments
            .OrderBy(x => x.OccurredAt)
            .Select(AssignmentDto.From)
            .ToList();
        var transfers = conversation.Transfers
            .OrderBy(x => x.RequestedAt)
            .Select(TransferDto.From)
            .ToList();
        var notes = conversation.Notes
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.CreatedAt)
            .Select(NoteDto.From)
            .ToList();
        var tagIds = conversation.Tags
            .Select(x => x.TagId)
            .ToList();

        return new SupportRecordDto(
            ConversationDto.From(conversation),
            assignments,
            transfers,
            notes,
            tagIds,
            conversation.Rating?.Comment ?? string.Empty);
    }
}
