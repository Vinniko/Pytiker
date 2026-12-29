using Microsoft.Extensions.DependencyInjection;
using Pityker.Application;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.Infrastructure;

public static class PitykerServiceCollectionExtensions
{
    /// <summary>Регистрирует всё ядро приложения. Один и тот же метод вызывают Desktop и тесты.</summary>
    public static IServiceCollection AddPityker(this IServiceCollection services) =>
        services.AddBuses(ApplicationAssembly.Instance);
}
