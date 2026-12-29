using Pityker.Domain.MessageBus;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;
using Pityker.Testing.TestCases;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class CommandBusStubTests : UnitTestCase
{
    private readonly CommandBusStub _stub = new();

    [Fact]
    public async Task DispatchAsync_ResultIsSet_ReturnsItAndRecordsCommand()
    {
        var command = new CountCommand();
        _stub.SetResult<CountCommand, int>(42);

        var result = await _stub.DispatchAsync(command, CancellationToken);

        Assert.Equal(42, result);
        Assert.Same(command, Assert.Single(_stub.Dispatched));
    }

    [Fact]
    public async Task DispatchAsync_CommandWithoutResult_NeedsNoSetup()
    {
        await _stub.DispatchAsync(new VoidCommand(), CancellationToken);

        Assert.IsType<VoidCommand>(Assert.Single(_stub.Dispatched));
    }

    [Fact]
    public async Task DispatchAsync_ResultIsNotSet_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _stub.DispatchAsync(new CountCommand(), CancellationToken));
    }

    [Fact]
    public async Task DispatchAsync_ExceptionIsSet_ThrowsIt()
    {
        var expected = new TimeoutException();
        _stub.SetException<VoidCommand>(expected);

        var actual = await Assert.ThrowsAsync<TimeoutException>(
            () => _stub.DispatchAsync(new VoidCommand(), CancellationToken));

        Assert.Same(expected, actual);
    }

    private sealed record CountCommand : ICommand<int>;

    private sealed record VoidCommand : ICommand<Unit>;
}
