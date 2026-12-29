using Pityker.Infrastructure.Database;
using Pityker.Testing.Database;
using Xunit;

namespace Pityker.Testing.TestCases;

/// <summary>
/// Тест с настоящей SQLite. База одна на запуск, перед каждым тестом таблицы очищаются,
/// поэтому такие тесты выполняются по очереди.
/// </summary>
[Collection("Database")]
public abstract class DatabaseTestCase : FunctionalTestCase
{
    private DatabaseFixture? _database;

    protected PitykerDbContext DbContext => GetService<PitykerDbContext>();

    protected override string DatabasePath =>
        _database?.DatabasePath ?? throw new InvalidOperationException("База ещё не подготовлена");

    public override async ValueTask InitializeAsync()
    {
        _database = await TestContext.Current.GetFixture<DatabaseFixture>()
            ?? throw new InvalidOperationException("В тестовом проекте не подключён DatabaseFixture");
        await _database.ClearAsync(CancellationToken);

        await base.InitializeAsync();
    }
}
