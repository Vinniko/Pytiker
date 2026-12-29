using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Pityker.Domain.MessageBus;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure.MessageBus;
using Pityker.Testing.TestCases;

namespace Pityker.UnitTests.Infrastructure.MessageBus;

public class BusServiceCollectionExtensionsTests : UnitTestCase
{
    private readonly ServiceCollection _services = new();

    [Fact]
    public void AddBuses_Always_RegistersBothBuses()
    {
        _services.AddBuses(AssemblyWith());

        AssertRegistered(typeof(ICommandBus), typeof(CommandBus), ServiceLifetime.Singleton);
        AssertRegistered(typeof(IQueryBus), typeof(QueryBus), ServiceLifetime.Singleton);
    }

    [Fact]
    public void AddBuses_AssemblyWithHandlers_RegistersThemAsScoped()
    {
        _services.AddBuses(AssemblyWith(typeof(CommandHandler), typeof(QueryHandler)));

        AssertRegistered(typeof(ICommandHandler<Command, Unit>), typeof(CommandHandler), ServiceLifetime.Scoped);
        AssertRegistered(typeof(IQueryHandler<Query, int>), typeof(QueryHandler), ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddBuses_AbstractHandlerAndOtherTypes_AreSkipped()
    {
        _services.AddBuses(AssemblyWith(typeof(AbstractHandler), typeof(string)));

        Assert.Equal(2, _services.Count);
    }

    [Fact]
    public void AddBuses_TwoHandlersForOneCommand_Throws()
    {
        var assembly = AssemblyWith(typeof(CommandHandler), typeof(DuplicateCommandHandler));

        var exception = Assert.Throws<InvalidOperationException>(() => _services.AddBuses(assembly));

        Assert.Contains(nameof(CommandHandler), exception.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(DuplicateCommandHandler), exception.Message, StringComparison.Ordinal);
    }

    private static Assembly AssemblyWith(params Type[] types)
    {
        var assembly = Substitute.For<Assembly>();
        assembly.GetTypes().Returns(types);
        return assembly;
    }

    private void AssertRegistered(Type service, Type implementation, ServiceLifetime lifetime)
    {
        var descriptor = Assert.Single(_services, item => item.ServiceType == service);
        Assert.Equal(implementation, descriptor.ImplementationType);
        Assert.Equal(lifetime, descriptor.Lifetime);
    }

    private sealed record Command : ICommand<Unit>;

    private sealed record Query : IQuery<int>;

    private abstract class AbstractHandler : ICommandHandler<Command, Unit>
    {
        public abstract Task<Unit> HandleAsync(Command command, CancellationToken cancellationToken);
    }

    private sealed class CommandHandler : ICommandHandler<Command, Unit>
    {
        public Task<Unit> HandleAsync(Command command, CancellationToken cancellationToken) => Task.FromResult(default(Unit));
    }

    private sealed class DuplicateCommandHandler : ICommandHandler<Command, Unit>
    {
        public Task<Unit> HandleAsync(Command command, CancellationToken cancellationToken) => Task.FromResult(default(Unit));
    }

    private sealed class QueryHandler : IQueryHandler<Query, int>
    {
        public Task<int> HandleAsync(Query query, CancellationToken cancellationToken) => Task.FromResult(0);
    }
}
