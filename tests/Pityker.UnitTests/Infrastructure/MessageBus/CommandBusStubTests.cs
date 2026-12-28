using Pityker.Domain.MessageBus;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class CommandBusStubTests
{
    private readonly CommandBusStub _stub = new();

    [Fact]
    public async Task DispatchAsync_ResultIsSet_ReturnsItAndRecordsCommand()
    {
        var command = new CountCommand();
        _stub.SetResult<CountCommand, int>(42);

        var result = await _stub.DispatchAsync(command, TestContext.Current.CancellationToken);

        Assert.Equal(42, result);
        Assert.Same(command, Assert.Single(_stub.Dispatched));
    }

    [Fact]
    public async Task DispatchAsync_CommandWithoutResult_NeedsNoSetup()
    {
        await _stub.DispatchAsync(new VoidCommand(), TestContext.Current.CancellationToken);

        Assert.IsType<VoidCommand>(Assert.Single(_stub.Dispatched));
    }

    [Fact]
    public async Task DispatchAsync_ResultIsNotSet_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _stub.DispatchAsync(new CountCommand(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DispatchAsync_ExceptionIsSet_ThrowsIt()
    {
        var expected = new TimeoutException();
        _stub.SetException<VoidCommand>(expected);

        var actual = await Assert.ThrowsAsync<TimeoutException>(
            () => _stub.DispatchAsync(new VoidCommand(), TestContext.Current.CancellationToken));

        Assert.Same(expected, actual);
    }

    private sealed record CountCommand : ICommand<int>;

    private sealed record VoidCommand : ICommand<Unit>;
}
