using Microsoft.Extensions.Configuration;
using Pityker.Infrastructure.Database;

namespace Pityker.Testing;

/// <summary>Настройки тестов из <c>appsettings.Test.json</c> в корне репозитория.</summary>
public static class TestSettings
{
    private static readonly IConfiguration Configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.Test.json")
        .Build();

    /// <summary>Название тестовой базы, без папки и расширения.</summary>
    public static string DatabaseName => Configuration.GetDatabaseName();

    /// <summary>Путь для тестов без базы: папки не существует, поэтому обращение к базе сразу даст ошибку.</summary>
    public static string MissingDatabasePath =>
        Path.Combine(Path.GetTempPath(), "pityker-no-database", $"{DatabaseName}.db");
}
