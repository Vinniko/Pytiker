using Microsoft.Extensions.DependencyInjection;
using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

/// <summary>Каждая команда выполняется в своём DI-scope, чтобы не делить DbContext с другими.</summary>
public sealed class CommandBus(IServiceScopeFactory scopeFactory) : ICommandBus
{
    public async Task<TResult> DispatchAsync<TResult>(
        ICommand<TResult> command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        // Тип команды известен только во время выполнения, обёртка возвращает его в обобщённый код
        var invoker = (IInvoker<TResult>)Activator.CreateInstance(
            typeof(Invoker<,>).MakeGenericType(command.GetType(), typeof(TResult)))!;

        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;

        Func<Task<TResult>> pipeline = () => invoker.InvokeAsync(services, command, cancellationToken);

        foreach (var middleware in services.GetServices<ICommandMiddleware>().Reverse())
        {
            var next = pipeline;
            pipeline = () => middleware.HandleAsync(command, next, cancellationToken);
        }

        return await pipeline();
    }

    private interface IInvoker<TResult>
    {
        Task<TResult> InvokeAsync(
            IServiceProvider services,
            ICommand<TResult> command,
            CancellationToken cancellationToken);
    }

    private sealed class Invoker<TCommand, TResult> : IInvoker<TResult>
        where TCommand : ICommand<TResult>
    {
        public Task<TResult> InvokeAsync(
            IServiceProvider services,
            ICommand<TResult> command,
            CancellationToken cancellationToken) =>
            services.GetRequiredService<ICommandHandler<TCommand, TResult>>()
                .HandleAsync((TCommand)command, cancellationToken);
    }
}
