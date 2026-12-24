namespace NovaCore.Chat.Application.Webhooks.Zalo.ReceiveZaloWebhook;

public sealed record ReceiveZaloWebhookCommand(
    string Body,
    string Signature) : ICommand<bool>;
