namespace Pityker.Domain.MessageBus.Interfaces;

/// <summary>Запрос: только читает и возвращает готовую модель.</summary>
#pragma warning disable S2326 // TResult связывает запрос с типом результата, в самом интерфейсе он не нужен
public interface IQuery<out TResult>;
#pragma warning restore S2326
