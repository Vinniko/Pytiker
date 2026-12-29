using Microsoft.Extensions.DependencyInjection;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;
using Pityker.Testing.TestCases;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class TestBusServiceCollectionExtensionsTests : UnitTestCase
{
    [Fact]
    public async Task UseTestBuses_AfterAddBuses_ReplacesBothBuses()
    {
        var services = new ServiceCollection();
        services.AddBuses(typeof(ICommandBus).Assembly).UseTestBuses();
        await using var provider = services.BuildServiceProvider(validateScopes: true);

        Assert.Same(provider.GetRequiredService<TestCommandBus>(), Assert.Single(provider.GetServices<ICommandBus>()));
        Assert.Same(provider.GetRequiredService<TestQueryBus>(), Assert.Single(provider.GetServices<IQueryBus>()));
    }
}
