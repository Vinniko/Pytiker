using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

/// <summary>Не выполняет запросы, только запоминает их и возвращает заданный результат.</summary>
public sealed class QueryBusStub : IQueryBus
{
    private readonly MessageStub _stub = new();

    public IReadOnlyList<object> Asked => _stub.Messages;

    public void SetResult<TQuery, TResult>(TResult result)
        where TQuery : IQuery<TResult> =>
        _stub.SetResponse(typeof(TQuery), () => result);

    public void SetException<TQuery>(Exception exception) =>
        _stub.SetResponse(typeof(TQuery), () => throw exception);

    /// <exception cref="InvalidOperationException">Результат запроса не задан.</exception>
    public async Task<TResult> AskAsync<TResult>(
        IQuery<TResult> query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        await Task.CompletedTask;
        Record(query);

        return _stub.TryRespond<TResult>(query, out var result)
            ? result
            : throw new InvalidOperationException($"Не задан результат для {query.GetType().Name}, вызовите SetResult");
    }

    internal void Record(object query) => _stub.Record(query);
}
