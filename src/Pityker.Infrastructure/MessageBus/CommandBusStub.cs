using Pityker.Domain.MessageBus;
using Pityker.Domain.MessageBus.Interfaces;

namespace Pityker.Infrastructure.MessageBus;

/// <summary>Не выполняет команды, только запоминает их и возвращает заданный результат.</summary>
public sealed class CommandBusStub : ICommandBus
{
    private readonly MessageStub _stub = new();

    public IReadOnlyList<object> Dispatched => _stub.Messages;

    public void SetResult<TCommand, TResult>(TResult result)
        where TCommand : ICommand<TResult> =>
        _stub.SetResponse(typeof(TCommand), () => result);

    public void SetException<TCommand>(Exception exception) =>
        _stub.SetResponse(typeof(TCommand), () => throw exception);

    /// <exception cref="InvalidOperationException">Команда возвращает результат, но он не задан.</exception>
    public async Task<TResult> DispatchAsync<TResult>(
        ICommand<TResult> command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        await Task.CompletedTask;
        Record(command);

        if (_stub.TryRespond<TResult>(command, out var result) || typeof(TResult) == typeof(Unit))
        {
            return result;
        }

        throw new InvalidOperationException($"Не задан результат для {command.GetType().Name}, вызовите SetResult");
    }

    internal void Record(object command) => _stub.Record(command);
}
