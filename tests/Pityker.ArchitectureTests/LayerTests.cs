using NetArchTest.Rules;
using Pityker.Infrastructure.MessageBus;
using Pityker.Testing.TestCases;

namespace Pityker.ArchitectureTests;

public class LayerTests : UnitTestCase
{
    [Fact]
    public void Domain_DependsOnlyOnSystem()
    {
        AssertRule(Types.InAssembly(PitykerAssemblies.Domain)
            .Should().OnlyHaveDependenciesOn("System", "Pityker.Domain"));
    }

    [Fact]
    public void Application_DependsOnlyOnDomain()
    {
        AssertRule(Types.InAssembly(PitykerAssemblies.Application)
            .Should().OnlyHaveDependenciesOn("System", "Pityker.Domain", "Pityker.Application"));
    }

    [Fact]
    public void Ui_DoesNotDependOnInfrastructure()
    {
        AssertRule(Types.InAssembly(PitykerAssemblies.Ui)
            .ShouldNot().HaveDependencyOn("Pityker.Infrastructure"));
    }

    [Fact]
    public void Desktop_DoesNotUseTestBuses()
    {
        AssertRule(Types.InAssembly(PitykerAssemblies.Desktop)
            .ShouldNot().HaveDependencyOnAny(
                typeof(TestBusServiceCollectionExtensions).FullName,
                typeof(TestCommandBus).FullName,
                typeof(TestQueryBus).FullName,
                typeof(CommandBusStub).FullName,
                typeof(QueryBusStub).FullName));
    }

    private static void AssertRule(ConditionList rule)
    {
        var violators = rule.GetResult().FailingTypeNames ?? [];

        Assert.Empty(violators);
    }
}
