using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;
using Pityker.Testing.TestCases;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class QueryBusStubTests : UnitTestCase
{
    private readonly QueryBusStub _stub = new();

    [Fact]
    public async Task AskAsync_ResultsForDifferentQueries_DoNotDependOnOrder()
    {
        var countQuery = new CountQuery();
        var nameQuery = new NameQuery();
        _stub.SetResult<NameQuery, string>("name");
        _stub.SetResult<CountQuery, int>(42);

        var count = await _stub.AskAsync(countQuery, CancellationToken);
        var name = await _stub.AskAsync(nameQuery, CancellationToken);

        Assert.Equal(42, count);
        Assert.Equal("name", name);
        Assert.Collection(
            _stub.Asked,
            query => Assert.Same(countQuery, query),
            query => Assert.Same(nameQuery, query));
    }

    [Fact]
    public async Task AskAsync_ResultIsNotSet_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _stub.AskAsync(new CountQuery(), CancellationToken));
    }

    [Fact]
    public async Task AskAsync_ExceptionIsSet_ThrowsIt()
    {
        var expected = new TimeoutException();
        _stub.SetException<CountQuery>(expected);

        var actual = await Assert.ThrowsAsync<TimeoutException>(
            () => _stub.AskAsync(new CountQuery(), CancellationToken));

        Assert.Same(expected, actual);
    }

    private sealed record CountQuery : IQuery<int>;

    private sealed record NameQuery : IQuery<string>;
}
