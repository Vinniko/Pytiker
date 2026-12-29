using Microsoft.Extensions.Configuration;

namespace Pityker.Infrastructure.Database;

public static class DatabaseConfigurationExtensions
{
    private const string NameKey = "Database:Name";

    /// <summary>Название файла базы из настроек, без папки и расширения.</summary>
    /// <exception cref="InvalidOperationException">Название не задано.</exception>
    public static string GetDatabaseName(this IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        return configuration[NameKey] is { } name && !string.IsNullOrWhiteSpace(name)
            ? name
            : throw new InvalidOperationException($"В настройках не задано {NameKey}");
    }
}
