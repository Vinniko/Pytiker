namespace Pityker.Domain.MessageBus.Interfaces;

/// <summary>
/// Шаг вокруг обработки любой команды: логирование, транзакция и т. п.
/// Выполняются в порядке регистрации, первый — самый внешний.
/// </summary>
public interface ICommandMiddleware
{
    Task<TResult> HandleAsync<TResult>(
        ICommand<TResult> command,
        Func<Task<TResult>> nextStep,
        CancellationToken cancellationToken);
}
