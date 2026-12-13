namespace NovaCore.Chat.Application.Features.Events.Commands.ApplyTenantVersion;

public sealed record ApplyTenantVersionCommand(Guid TenantId) : ICommand;
