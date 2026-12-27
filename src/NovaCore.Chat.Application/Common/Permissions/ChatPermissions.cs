namespace NovaCore.Chat.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
/// <remarks>
/// Direct and group chat need a signed-in user only.
/// </remarks>
public static class ChatPermissions
{
    public static class Support
    {
        /// <summary>Read every support conversation and its history</summary>
        public const string View = "chat-service:supports:view";
        /// <summary>Accept, transfer and complete support conversations</summary>
        public const string Serve = "chat-service:supports:serve";
    }

    public static class Setup
    {
        /// <summary>Read the queues and labels</summary>
        public const string View = "chat-service:setups:view";
        /// <summary>Create</summary>
        public const string Create = "chat-service:setups:create";
        /// <summary>Change</summary>
        public const string Update = "chat-service:setups:update";
    }

    public static class Contact
    {
        /// <summary>Read customer contacts</summary>
        public const string View = "chat-service:contacts:view";
        /// <summary>Change</summary>
        public const string Update = "chat-service:contacts:update";
    }

    public static class SystemMessage
    {
        /// <summary>Post notices of other services into conversations</summary>
        public const string Send = "chat-service:system-messages:send";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "chat-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "chat-service:dead-letters:retry";
    }
}
