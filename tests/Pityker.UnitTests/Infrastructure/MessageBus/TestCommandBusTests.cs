using NSubstitute;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class TestCommandBusTests
{
    private readonly ICommandBus _realBus = Substitute.For<ICommandBus>();
    private readonly Message _message = new();
    private readonly TestCommandBus _bus;

    public TestCommandBusTests()
    {
        _realBus.DispatchAsync(_message, Arg.Any<CancellationToken>()).Returns(1);
        _bus = new TestCommandBus(_realBus, new CommandBusStub());
    }

    [Fact]
    public async Task DispatchAsync_ByDefault_UsesRealBusAndRecords()
    {
        var result = await _bus.DispatchAsync(_message, TestContext.Current.CancellationToken);

        Assert.Equal(1, result);
        Assert.Same(_message, Assert.Single(_bus.Dispatched));
    }

    [Fact]
    public async Task DispatchAsync_StubEnabled_DoesNotCallRealBusAndRecordsOnce()
    {
        _bus.EnableStub().SetResult<Message, int>(2);

        var result = await _bus.DispatchAsync(_message, TestContext.Current.CancellationToken);

        Assert.Equal(2, result);
        Assert.Same(_message, Assert.Single(_bus.Dispatched));
        await _realBus.DidNotReceive().DispatchAsync(Arg.Any<ICommand<int>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DispatchAsync_StubDisabledAgain_UsesRealBus()
    {
        _bus.EnableStub().SetResult<Message, int>(2);
        _bus.DisableStub();

        var result = await _bus.DispatchAsync(_message, TestContext.Current.CancellationToken);

        Assert.Equal(1, result);
    }

    private sealed record Message : ICommand<int>;
}
