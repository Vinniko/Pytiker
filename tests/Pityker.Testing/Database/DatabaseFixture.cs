using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pityker.Infrastructure.Database;
using Xunit;

namespace Pityker.Testing.Database;

/// <summary>
/// Одна база на запуск тестового проекта: миграции применяются один раз, в конце файл удаляется.
/// Подключается в проекте строкой <c>[assembly: AssemblyFixture(typeof(DatabaseFixture))]</c>.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    /// <summary>Уникальный хвост не даёт параллельным запускам взять один и тот же файл.</summary>
    public string DatabasePath { get; } =
        Path.Combine(Path.GetTempPath(), $"{TestSettings.DatabaseName}-{Guid.NewGuid():N}.db");

    public async ValueTask InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<PitykerDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = DatabasePath }.ToString())
            .Options;

        await using var context = new PitykerDbContext(options);
        await context.Database.MigrateAsync();
    }

    /// <summary>Удаляет все строки, кроме истории миграций. Схема остаётся.</summary>
    public async Task ClearAsync(CancellationToken cancellationToken)
    {
        // Отдельное соединение без проверки внешних ключей: порядок очистки таблиц не важен
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            ForeignKeys = false,
            Pooling = false,
        };
        await using var connection = new SqliteConnection(connectionString.ToString());
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();

        command.CommandText =
            """
            SELECT group_concat('DELETE FROM "' || replace(name, '"', '""') || '";', ' ')
            FROM sqlite_master
            WHERE type = 'table' AND name NOT LIKE 'sqlite\_%' ESCAPE '\' AND name NOT LIKE '\_\_EF%' ESCAPE '\'
            """;

        if (await command.ExecuteScalarAsync(cancellationToken) is not string deleteAll)
        {
            return;
        }

#pragma warning disable CA2100 // Запрос собран из имён таблиц самой тестовой базы, внешнего ввода нет
        command.CommandText = $"BEGIN; {deleteAll} COMMIT;";
#pragma warning restore CA2100
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        // Пул держит файл открытым, без очистки Windows не даст его удалить
        SqliteConnection.ClearAllPools();
        File.Delete(DatabasePath);

        return ValueTask.CompletedTask;
    }
}
