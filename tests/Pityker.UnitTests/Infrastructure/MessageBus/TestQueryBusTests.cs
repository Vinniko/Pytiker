using NSubstitute;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class TestQueryBusTests
{
    private readonly IQueryBus _realBus = Substitute.For<IQueryBus>();
    private readonly Message _message = new();
    private readonly TestQueryBus _bus;

    public TestQueryBusTests()
    {
        _realBus.AskAsync(_message, Arg.Any<CancellationToken>()).Returns(1);
        _bus = new TestQueryBus(_realBus, new QueryBusStub());
    }

    [Fact]
    public async Task AskAsync_ByDefault_UsesRealBusAndRecords()
    {
        var result = await _bus.AskAsync(_message, TestContext.Current.CancellationToken);

        Assert.Equal(1, result);
        Assert.Same(_message, Assert.Single(_bus.Asked));
    }

    [Fact]
    public async Task AskAsync_StubEnabled_DoesNotCallRealBusAndRecordsOnce()
    {
        _bus.EnableStub().SetResult<Message, int>(2);

        var result = await _bus.AskAsync(_message, TestContext.Current.CancellationToken);

        Assert.Equal(2, result);
        Assert.Same(_message, Assert.Single(_bus.Asked));
        await _realBus.DidNotReceive().AskAsync(Arg.Any<IQuery<int>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AskAsync_StubDisabledAgain_UsesRealBus()
    {
        _bus.EnableStub().SetResult<Message, int>(2);
        _bus.DisableStub();

        var result = await _bus.AskAsync(_message, TestContext.Current.CancellationToken);

        Assert.Equal(1, result);
    }

    private sealed record Message : IQuery<int>;
}
