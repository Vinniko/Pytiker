namespace Pityker.Domain.MessageBus.Interfaces;

public interface IQueryBus
{
    Task<TResult> AskAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);
}
