using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class QueryBusStubTests
{
    private readonly QueryBusStub _stub = new();

    [Fact]
    public async Task AskAsync_ResultsForDifferentQueries_DoNotDependOnOrder()
    {
        _stub.SetResult<NameQuery, string>("name");
        _stub.SetResult<CountQuery, int>(42);

        var count = await _stub.AskAsync(new CountQuery(), TestContext.Current.CancellationToken);
        var name = await _stub.AskAsync(new NameQuery(), TestContext.Current.CancellationToken);

        Assert.Equal(42, count);
        Assert.Equal("name", name);
        Assert.Equal([new CountQuery(), new NameQuery()], _stub.Asked);
    }

    [Fact]
    public async Task AskAsync_ResultIsNotSet_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _stub.AskAsync(new CountQuery(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AskAsync_ExceptionIsSet_ThrowsIt()
    {
        var expected = new TimeoutException();
        _stub.SetException<CountQuery>(expected);

        var actual = await Assert.ThrowsAsync<TimeoutException>(
            () => _stub.AskAsync(new CountQuery(), TestContext.Current.CancellationToken));

        Assert.Same(expected, actual);
    }

    private sealed record CountQuery : IQuery<int>;

    private sealed record NameQuery : IQuery<string>;
}
