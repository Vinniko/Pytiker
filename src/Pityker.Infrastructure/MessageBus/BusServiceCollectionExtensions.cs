using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

public static class BusServiceCollectionExtensions
{
    private static readonly Type[] HandlerInterfaces = [typeof(ICommandHandler<,>), typeof(IQueryHandler<,>)];

    /// <summary>Регистрирует обе шины и все обработчики из сборки.</summary>
    /// <exception cref="InvalidOperationException">У команды или запроса больше одного обработчика.</exception>
    public static IServiceCollection AddBuses(this IServiceCollection services, Assembly handlersAssembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(handlersAssembly);

        services.AddSingleton<ICommandBus, CommandBus>();
        services.AddSingleton<IQueryBus, QueryBus>();

        var handlers =
            from type in handlersAssembly.GetTypes()
            where type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
            from contract in type.GetInterfaces()
            where contract.IsGenericType && HandlerInterfaces.Contains(contract.GetGenericTypeDefinition())
            select (Message: contract.GetGenericArguments()[0], Contract: contract, Type: type);

        foreach (var group in handlers.GroupBy(handler => handler.Message))
        {
            var found = group.ToList();

            if (found.Count > 1)
            {
                var names = string.Join(", ", found.Select(handler => handler.Type.FullName));
                throw new InvalidOperationException($"Несколько обработчиков для {group.Key.FullName}: {names}");
            }

            services.AddScoped(found[0].Contract, found[0].Type);
        }

        return services;
    }
}
