using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

/// <summary>Переключается между настоящей шиной (по умолчанию) и стабом. Запросы запоминает в обоих режимах.</summary>
public sealed class TestQueryBus(IQueryBus realBus, QueryBusStub stub) : IQueryBus
{
    private bool _stubEnabled;

    public IReadOnlyList<object> Asked => stub.Asked;

    /// <summary>Включает стаб и возвращает его, чтобы сразу задать результаты.</summary>
    public QueryBusStub EnableStub()
    {
        _stubEnabled = true;
        return stub;
    }

    public void DisableStub() => _stubEnabled = false;

    public Task<TResult> AskAsync<TResult>(
        IQuery<TResult> query,
        CancellationToken cancellationToken = default)
    {
        if (_stubEnabled)
        {
            return stub.AskAsync(query, cancellationToken);
        }

        stub.Record(query);
        return realBus.AskAsync(query, cancellationToken);
    }
}
