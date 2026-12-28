namespace Pityker.Infrastructure.MessageBus;

/// <summary>Общая часть стабов шин: запоминает сообщения и отдаёт ответы, заданные для их типов.</summary>
internal sealed class MessageStub
{
    private readonly List<object> _messages = [];
    private readonly Dictionary<Type, Func<object?>> _responses = [];

    public IReadOnlyList<object> Messages => _messages;

    public void Record(object message) => _messages.Add(message);

    public void SetResponse(Type messageType, Func<object?> response) => _responses[messageType] = response;

    public bool TryRespond<TResult>(object message, out TResult result)
    {
        if (!_responses.TryGetValue(message.GetType(), out var response))
        {
            result = default!;
            return false;
        }

        result = (TResult)response()!;
        return true;
    }
}
