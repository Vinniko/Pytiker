using Microsoft.Extensions.DependencyInjection;
using Pityker.Infrastructure;
using Xunit;

namespace Pityker.Testing.TestCases;

/// <summary>Общая часть тестов с DI-контейнером: у каждого теста свой контейнер и свой scope.</summary>
public abstract class ContainerTestCase : IAsyncLifetime
{
    private ServiceProvider? _provider;
    private AsyncServiceScope _scope;

    /// <summary>Отменяется, когда останавливают прогон тестов.</summary>
    protected static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    /// <summary>Без <c>DatabaseTestCase</c> базы нет: обращение к ней завершится ошибкой.</summary>
    protected virtual string DatabasePath => TestSettings.MissingDatabasePath;

    public virtual ValueTask InitializeAsync()
    {
        var services = new ServiceCollection();
        services.AddPityker(DatabasePath);
        ConfigureServices(services);

        _provider = services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        _scope = _provider.CreateAsyncScope();

        return ValueTask.CompletedTask;
    }

    public virtual async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        if (_provider is null)
        {
            return;
        }

        await _scope.DisposeAsync();
        await _provider.DisposeAsync();
    }

    /// <summary>Место для подмены зависимостей. Вызывается после регистрации всего приложения.</summary>
    protected virtual void ConfigureServices(IServiceCollection services)
    {
    }

    protected T GetService<T>()
        where T : notnull =>
        _scope.ServiceProvider.GetRequiredService<T>();
}
