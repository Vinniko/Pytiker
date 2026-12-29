using Microsoft.EntityFrameworkCore;
using Pityker.Testing.TestCases;

namespace Pityker.FunctionalTests.Infrastructure.Database;

public class PitykerDbContextTests : DatabaseTestCase
{
    [Fact]
    public async Task Database_AfterMigrations_IsUpToDate()
    {
        Assert.True(await DbContext.Database.CanConnectAsync(CancellationToken));
        Assert.Empty(await DbContext.Database.GetPendingMigrationsAsync(CancellationToken));
        Assert.False(DbContext.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Database_ForeignKeys_AreEnforced()
    {
        var enabled = await DbContext.Database
            .SqlQueryRaw<int>("SELECT foreign_keys AS Value FROM pragma_foreign_keys")
            .SingleAsync(CancellationToken);

        Assert.Equal(1, enabled);
    }
}
