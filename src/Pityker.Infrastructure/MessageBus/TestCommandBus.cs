using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

/// <summary>Переключается между настоящей шиной (по умолчанию) и стабом. Команды запоминает в обоих режимах.</summary>
public sealed class TestCommandBus(ICommandBus realBus, CommandBusStub stub) : ICommandBus
{
    private bool _stubEnabled;

    public IReadOnlyList<object> Dispatched => stub.Dispatched;

    /// <summary>Включает стаб и возвращает его, чтобы сразу задать результаты.</summary>
    public CommandBusStub EnableStub()
    {
        _stubEnabled = true;
        return stub;
    }

    public void DisableStub() => _stubEnabled = false;

    public Task<TResult> DispatchAsync<TResult>(
        ICommand<TResult> command,
        CancellationToken cancellationToken = default)
    {
        if (_stubEnabled)
        {
            return stub.DispatchAsync(command, cancellationToken);
        }

        stub.Record(command);
        return realBus.DispatchAsync(command, cancellationToken);
    }
}
