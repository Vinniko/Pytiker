using Microsoft.Data.Sqlite;
using Pityker.Testing.Database;
using Pityker.Testing.TestCases;

namespace Pityker.FunctionalTests.Testing.Database;

public class DatabaseFixtureTests : UnitTestCase
{
    [Fact]
    public async Task ClearAsync_RelatedTablesWithRows_DeletesRowsAndKeepsSchema()
    {
        await using var database = new DatabaseFixture();
        await database.InitializeAsync();
        await using var connection = new SqliteConnection($"Data Source={database.DatabasePath};Pooling=False");
        await connection.OpenAsync(CancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE Parent (Id INTEGER PRIMARY KEY);
            CREATE TABLE Child (ParentId INTEGER NOT NULL REFERENCES Parent (Id) ON DELETE RESTRICT);
            INSERT INTO Parent VALUES (1);
            INSERT INTO Child VALUES (1);
            """;
        await command.ExecuteNonQueryAsync(CancellationToken);

        await database.ClearAsync(CancellationToken);

        command.CommandText = "SELECT (SELECT count(*) FROM Parent) + (SELECT count(*) FROM Child)";
        Assert.Equal(0L, await command.ExecuteScalarAsync(CancellationToken));
        await connection.CloseAsync();
    }
}
