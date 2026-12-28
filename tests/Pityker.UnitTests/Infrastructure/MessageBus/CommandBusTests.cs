using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class CommandBusTests
{
    private readonly ServiceCollection _services = new();
    private readonly ICommandHandler<TestCommand, int> _handler = Substitute.For<ICommandHandler<TestCommand, int>>();
    private readonly TestCommand _command = new();

    [Fact]
    public async Task DispatchAsync_HandlerRegistered_ReturnsItsResult()
    {
        var token = TestContext.Current.CancellationToken;
        _services.AddSingleton(_handler);
        _handler.HandleAsync(_command, token).Returns(42);

        var result = await DispatchAsync();

        Assert.Equal(42, result);
        await _handler.Received(1).HandleAsync(_command, token);
    }

    [Fact]
    public async Task DispatchAsync_NoHandler_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(DispatchAsync);
    }

    [Fact]
    public async Task DispatchAsync_SeveralMiddlewares_RunInRegistrationOrderAroundHandler()
    {
        var calls = new List<string>();
        _services.AddSingleton(_handler);
        _services.AddSingleton<ICommandMiddleware>(new RecordingMiddleware("outer", calls));
        _services.AddSingleton<ICommandMiddleware>(new RecordingMiddleware("inner", calls));
        _handler.HandleAsync(Arg.Any<TestCommand>(), Arg.Any<CancellationToken>()).Returns(_ =>
        {
            calls.Add("handler");
            return 42;
        });

        var result = await DispatchAsync();

        Assert.Equal(42, result);
        Assert.Equal(["outer:before", "inner:before", "handler", "inner:after", "outer:after"], calls);
    }

    [Fact]
    public async Task DispatchAsync_MiddlewareDoesNotCallNext_HandlerIsNotCalled()
    {
        var middleware = Substitute.For<ICommandMiddleware>();
        middleware
            .HandleAsync(Arg.Any<ICommand<int>>(), Arg.Any<Func<Task<int>>>(), Arg.Any<CancellationToken>())
            .Returns(7);
        _services.AddSingleton(_handler);
        _services.AddSingleton(middleware);

        var result = await DispatchAsync();

        Assert.Equal(7, result);
        await _handler.DidNotReceive().HandleAsync(Arg.Any<TestCommand>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DispatchAsync_CalledTwice_CreatesAndDisposesScopePerCommand()
    {
        var created = new List<ScopedDependency>();
        _services.AddScoped(_ =>
        {
            var dependency = new ScopedDependency();
            created.Add(dependency);
            return dependency;
        });
        _services.AddScoped(provider =>
        {
            provider.GetRequiredService<ScopedDependency>();
            return _handler;
        });
        await using var provider = _services.BuildServiceProvider(validateScopes: true);
        var bus = new CommandBus(provider.GetRequiredService<IServiceScopeFactory>());

        await bus.DispatchAsync(_command, TestContext.Current.CancellationToken);
        await bus.DispatchAsync(_command, TestContext.Current.CancellationToken);

        Assert.Equal(2, created.Count);
        Assert.All(created, dependency => Assert.True(dependency.IsDisposed));
    }

    private async Task<int> DispatchAsync()
    {
        await using var provider = _services.BuildServiceProvider(validateScopes: true);
        var bus = new CommandBus(provider.GetRequiredService<IServiceScopeFactory>());

        return await bus.DispatchAsync(_command, TestContext.Current.CancellationToken);
    }

    public sealed record TestCommand : ICommand<int>;

    private sealed class RecordingMiddleware(string name, List<string> calls) : ICommandMiddleware
    {
        public async Task<TResult> HandleAsync<TResult>(
            ICommand<TResult> command,
            Func<Task<TResult>> nextStep,
            CancellationToken cancellationToken)
        {
            calls.Add($"{name}:before");
            var result = await nextStep();
            calls.Add($"{name}:after");
            return result;
        }
    }

    private sealed class ScopedDependency : IDisposable
    {
        public bool IsDisposed { get; private set; }

        public void Dispose() => IsDisposed = true;
    }
}
