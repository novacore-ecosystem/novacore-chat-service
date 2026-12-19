namespace NovaCore.Chat.Application.Common;

public static class ConversationAccess
{
    /// <summary>
    /// Stops callers who may not read the conversation; outsiders are told it does not exist
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <param name="actor">Caller</param>
    public static void EnsureCanRead(
        Conversation conversation,
        IChatActor actor)
    {
        if (conversation.FindActive(actor.Id) is not null || IsSupervisedBy(conversation, actor)) return;

        throw new NotFoundException(nameof(Conversation), conversation.Id);
    }

    /// <summary>
    /// Reads the membership of the caller
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <param name="actor">Caller</param>
    /// <returns>The participant</returns>
    public static ConversationParticipant EnsureMember(
        Conversation conversation,
        IChatActor actor)
        => conversation.FindActive(actor.Id)
            ?? throw new NotFoundException(nameof(Conversation), conversation.Id);

    /// <summary>
    /// Stops members whose role does not allow a group action
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <param name="actor">Caller</param>
    /// <param name="action">Action</param>
    public static void EnsureAllowed(
        Conversation conversation,
        IChatActor actor,
        GroupAction action)
    {
        var participant = EnsureMember(conversation, actor);
        if (!GroupPermissions.Allows(participant.Role, action))
            throw new ForbiddenException("Your role in this group does not allow this.");
    }

    /// <summary>
    /// Stops callers who are not the current owner of a support conversation
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <param name="actor">Caller</param>
    public static void EnsureAssignee(
        Conversation conversation,
        IChatActor actor)
    {
        if (conversation.AssigneeId != actor.Id)
            throw new ForbiddenException("Only the assignee can do this.");
    }

    /// <summary>
    /// Lists the people currently in the conversation
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <returns>A collection of ids</returns>
    public static IReadOnlyCollection<Guid> ActiveIds(Conversation conversation)
    {
        var ids = conversation.Participants
            .Where(x => x.IsActive)
            .Select(x => x.ParticipantId)
            .ToList();

        return ids;
    }

    /// <summary>
    /// Whether support staff may read it without being a member
    /// </summary>
    /// <param name="conversation">Conversation</param>
    /// <param name="actor">Actor</param>
    /// <returns>True when allowed</returns>
    private static bool IsSupervisedBy(
        Conversation conversation,
        IChatActor actor)
        => conversation.Type == ConversationType.Support
            && actor.Kind == ParticipantKind.User
            && (actor.Has(
                ChatPermissions.Support.View) || actor.Has(
                    ChatPermissions.Support.Serve));
}
