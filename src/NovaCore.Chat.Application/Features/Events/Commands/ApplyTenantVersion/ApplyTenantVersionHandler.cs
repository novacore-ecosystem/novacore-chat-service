using NovaCore.Chat.Application.Abstractions.Tenancy;

namespace NovaCore.Chat.Application.Features.Events.Commands.ApplyTenantVersion;

public sealed class ApplyTenantVersionHandler(
    ITenantContext tenantContext) : ICommandHandler<ApplyTenantVersionCommand>
{
    public async Task Handle(
        ApplyTenantVersionCommand request,
        CancellationToken ct = default)
    {
        await tenantContext.RefreshAsync(request.TenantId, ct);
    }
}
