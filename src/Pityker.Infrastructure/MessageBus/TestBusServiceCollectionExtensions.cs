using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

public static class TestBusServiceCollectionExtensions
{
    /// <summary>Подменяет шины на переключаемые. Вызывать после <c>AddBuses</c>.</summary>
    public static IServiceCollection UseTestBuses(this IServiceCollection services)
    {
        services.AddSingleton<CommandBus>();
        services.AddSingleton<QueryBus>();
        services.AddSingleton(provider =>
            new TestCommandBus(provider.GetRequiredService<CommandBus>(), new CommandBusStub()));
        services.AddSingleton(provider =>
            new TestQueryBus(provider.GetRequiredService<QueryBus>(), new QueryBusStub()));

        services.Replace(ServiceDescriptor.Singleton<ICommandBus>(provider =>
            provider.GetRequiredService<TestCommandBus>()));
        services.Replace(ServiceDescriptor.Singleton<IQueryBus>(provider =>
            provider.GetRequiredService<TestQueryBus>()));

        return services;
    }
}
