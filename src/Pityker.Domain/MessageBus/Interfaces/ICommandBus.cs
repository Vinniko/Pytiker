namespace Pityker.Domain.MessageBus.Interfaces;

public interface ICommandBus
{
    Task<TResult> DispatchAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
}
