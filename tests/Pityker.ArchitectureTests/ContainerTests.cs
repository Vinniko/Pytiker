using Microsoft.Extensions.DependencyInjection;
using Pityker.Domain.MessageBus.Interfaces;
using Pityker.Infrastructure;
using Pityker.Testing;
using Pityker.Testing.TestCases;

namespace Pityker.ArchitectureTests;

public class ContainerTests : UnitTestCase
{
    private readonly IServiceCollection _services =
        new ServiceCollection().AddPityker(TestSettings.MissingDatabasePath);

    [Fact]
    public async Task AddPityker_AllRegistrations_CanBeResolved()
    {
        var options = new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true };

        await using var provider = _services.BuildServiceProvider(options);

        Assert.NotNull(provider);
    }

    [Fact]
    public void AddPityker_EveryCommandAndQuery_HasHandler()
    {
        var withoutHandler =
            from type in PitykerAssemblies.Application.GetTypes()
            where type is { IsAbstract: false, IsInterface: false }
            from contract in type.GetInterfaces()
            where contract.IsGenericType
            let handler = GetHandlerType(type, contract)
            where handler is not null && _services.All(service => service.ServiceType != handler)
            select type.FullName;

        Assert.Empty(withoutHandler);
    }

    private static Type? GetHandlerType(Type message, Type contract)
    {
        var result = contract.GetGenericArguments()[0];
        var definition = contract.GetGenericTypeDefinition();

        if (definition == typeof(ICommand<>))
        {
            return typeof(ICommandHandler<,>).MakeGenericType(message, result);
        }

        return definition == typeof(IQuery<>)
            ? typeof(IQueryHandler<,>).MakeGenericType(message, result)
            : null;
    }
}
