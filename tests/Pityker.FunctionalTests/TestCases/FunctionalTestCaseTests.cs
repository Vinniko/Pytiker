using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;
using Pityker.Testing.TestCases;

namespace Pityker.FunctionalTests.TestCases;

public class FunctionalTestCaseTests : FunctionalTestCase
{
    [Fact]
    public void GetService_Buses_AreReal()
    {
        Assert.IsType<CommandBus>(GetService<ICommandBus>());
        Assert.IsType<QueryBus>(GetService<IQueryBus>());
    }
}
