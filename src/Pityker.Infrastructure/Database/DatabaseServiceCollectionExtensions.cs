using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Pityker.Infrastructure.Database;

public static class DatabaseServiceCollectionExtensions
{
    /// <summary>Подключает SQLite. Файл создаётся при первом применении миграций, не здесь.</summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, string databasePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);

        var connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();

        return services.AddDbContext<PitykerDbContext>(options => options.UseSqlite(connectionString));
    }
}
