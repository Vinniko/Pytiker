using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class QueryBusTests
{
    private readonly ServiceCollection _services = new();
    private readonly IQueryHandler<TestQuery, string> _handler = Substitute.For<IQueryHandler<TestQuery, string>>();
    private readonly TestQuery _query = new();

    [Fact]
    public async Task AskAsync_HandlerRegistered_ReturnsItsResult()
    {
        var token = TestContext.Current.CancellationToken;
        _services.AddSingleton(_handler);
        _handler.HandleAsync(_query, token).Returns("answer");

        var result = await AskAsync();

        Assert.Equal("answer", result);
        await _handler.Received(1).HandleAsync(_query, token);
    }

    [Fact]
    public async Task AskAsync_NoHandler_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(AskAsync);
    }

    [Fact]
    public async Task AskAsync_ScopedHandler_IsResolvedFromOwnScope()
    {
        var resolved = 0;
        _services.AddScoped(_ =>
        {
            resolved++;
            return _handler;
        });
        await using var provider = _services.BuildServiceProvider(validateScopes: true);
        var bus = new QueryBus(provider.GetRequiredService<IServiceScopeFactory>());

        await bus.AskAsync(_query, TestContext.Current.CancellationToken);
        await bus.AskAsync(_query, TestContext.Current.CancellationToken);

        Assert.Equal(2, resolved);
    }

    private async Task<string> AskAsync()
    {
        await using var provider = _services.BuildServiceProvider(validateScopes: true);
        var bus = new QueryBus(provider.GetRequiredService<IServiceScopeFactory>());

        return await bus.AskAsync(_query, TestContext.Current.CancellationToken);
    }

    public sealed record TestQuery : IQuery<string>;
}
