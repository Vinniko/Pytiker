namespace Pityker.Domain.MessageBus.Interfaces;

/// <summary>Команда: меняет состояние. Если возвращать нечего, результат — <see cref="Unit"/>.</summary>
#pragma warning disable S2326 // TResult связывает команду с типом результата, в самом интерфейсе он не нужен
public interface ICommand<out TResult>;
#pragma warning restore S2326
