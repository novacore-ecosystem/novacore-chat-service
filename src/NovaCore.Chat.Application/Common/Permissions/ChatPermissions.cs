namespace NovaCore.Chat.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
/// <remarks>
/// Direct and group chat need a signed-in user only.
/// </remarks>
public static class ChatPermissions
{
    public static class Support
    {
        /// <summary>Read every support conversation and its history.</summary>
        public const string View = "chat-support:view";
        /// <summary>Accept, transfer and complete support conversations.</summary>
        public const string Serve = "chat-support:serve";
    }

    public static class Setup
    {
        /// <summary>Read the queues and labels.</summary>
        public const string View = "chat-setup:view";
        /// <summary>Change queues, labels and reason suggestions.</summary>
        public const string Manage = "chat-setup:manage";
    }

    public static class Contact
    {
        /// <summary>Read customer contacts.</summary>
        public const string View = "chat-contact:view";
        /// <summary>Change customer contacts.</summary>
        public const string Manage = "chat-contact:manage";
    }

    public static class SystemMessage
    {
        /// <summary>Post notices of other services into conversations.</summary>
        public const string Send = "chat-system-message:send";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing.</summary>
        public const string View = "chat-dead-letter:view";
        /// <summary>Run failed events again.</summary>
        public const string Manage = "chat-dead-letter:manage";
    }
}
