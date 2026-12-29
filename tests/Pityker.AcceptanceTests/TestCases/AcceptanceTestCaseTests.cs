using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Testing.TestCases;

namespace Pityker.AcceptanceTests.TestCases;

public class AcceptanceTestCaseTests : AcceptanceTestCase
{
    [Fact]
    public void GetService_Buses_AreSwitchable()
    {
        Assert.Same(CommandBus, GetService<ICommandBus>());
        Assert.Same(QueryBus, GetService<IQueryBus>());
    }
}
