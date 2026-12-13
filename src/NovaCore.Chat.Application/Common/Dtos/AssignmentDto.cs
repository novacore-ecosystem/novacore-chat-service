namespace NovaCore.Chat.Application.Common.Dtos;

public sealed record AssignmentDto(
    AssignmentAction Action,
    AssignmentOutcome Outcome,
    Guid? ActorId,
    Guid? PreviousAssigneeId,
    Guid? NewAssigneeId,
    string Reason,
    DateTime OccurredAt)
{
    public static AssignmentDto From(ConversationAssignment assignment)
        => new(
            assignment.Action,
            assignment.Outcome,
            assignment.ActorId,
            assignment.PreviousAssigneeId,
            assignment.NewAssigneeId,
            assignment.Reason,
            assignment.OccurredAt);
}
