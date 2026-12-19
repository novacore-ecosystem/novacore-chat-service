using NovaCore.BuildingBlock.Migration;
using NovaCore.Chat.Application.Common.Permissions;
using NovaCore.Chat.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;
using NovaCore.Chat.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.Models;

namespace NovaCore.Chat.UnitTests.Migrator;

public class PermissionHistoryTests
{
    [Fact]
    public void The_history_matches_the_keys_declared_in_code()
    {
        var files = PermissionHistoryLoader.Load(
            PermissionHistoryLoader.SeedsFolder);
        var catalog = PermissionCatalogFolder.Fold(files);
        var declared = typeof(ChatPermissions)
            .GetNestedTypes()
            .SelectMany(x => x.GetFields())
            .Where(x => x.IsLiteral)
            .Select(x => (string)x.GetRawConstantValue()!);

        Should.NotThrow(() => PermissionCatalogVerifier.Verify(
            catalog,
            declared));
    }
}
