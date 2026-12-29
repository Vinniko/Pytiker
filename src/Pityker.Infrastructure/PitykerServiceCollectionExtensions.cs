using Microsoft.Extensions.DependencyInjection;
using Pityker.Application;
using Pityker.Infrastructure.Database;
using Pityker.Infrastructure.MessageBus;

namespace Pityker.Infrastructure;

public static class PitykerServiceCollectionExtensions
{
    /// <summary>Регистрирует всё ядро приложения. Один и тот же метод вызывают Desktop и тесты.</summary>
    /// <param name="services">Контейнер приложения.</param>
    /// <param name="databasePath">Путь к файлу SQLite.</param>
    public static IServiceCollection AddPityker(this IServiceCollection services, string databasePath) =>
        services
            .AddBuses(ApplicationAssembly.Instance)
            .AddDatabase(databasePath);
}
