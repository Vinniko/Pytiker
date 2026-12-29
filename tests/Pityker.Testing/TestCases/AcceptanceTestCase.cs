using Microsoft.Extensions.DependencyInjection;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.Testing.TestCases;

/// <summary>Тест точки входа: команда через шину или экран. Шины можно переключить на стаб.</summary>
public abstract class AcceptanceTestCase : ContainerTestCase
{
    protected TestCommandBus CommandBus => GetService<TestCommandBus>();

    protected TestQueryBus QueryBus => GetService<TestQueryBus>();

    protected override void ConfigureServices(IServiceCollection services) => services.UseTestBuses();
}
