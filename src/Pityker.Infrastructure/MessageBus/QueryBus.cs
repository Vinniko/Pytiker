using Microsoft.Extensions.DependencyInjection;
using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

/// <summary>Каждый запрос выполняется в своём DI-scope, чтобы не делить DbContext с другими.</summary>
public sealed class QueryBus(IServiceScopeFactory scopeFactory) : IQueryBus
{
    public async Task<TResult> AskAsync<TResult>(
        IQuery<TResult> query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // Тип запроса известен только во время выполнения, обёртка возвращает его в обобщённый код
        var invoker = (IInvoker<TResult>)Activator.CreateInstance(
            typeof(Invoker<,>).MakeGenericType(query.GetType(), typeof(TResult)))!;

        await using var scope = scopeFactory.CreateAsyncScope();

        return await invoker.InvokeAsync(scope.ServiceProvider, query, cancellationToken);
    }

    private interface IInvoker<TResult>
    {
        Task<TResult> InvokeAsync(
            IServiceProvider services,
            IQuery<TResult> query,
            CancellationToken cancellationToken);
    }

    private sealed class Invoker<TQuery, TResult> : IInvoker<TResult>
        where TQuery : IQuery<TResult>
    {
        public Task<TResult> InvokeAsync(
            IServiceProvider services,
            IQuery<TResult> query,
            CancellationToken cancellationToken) =>
            services.GetRequiredService<IQueryHandler<TQuery, TResult>>()
                .HandleAsync((TQuery)query, cancellationToken);
    }
}
