namespace BonkClient.Protocol.Events;

public class EventMessageRegistry
{
    private readonly Dictionary<int, List<Action<IReadOnlyList<object?>>>> _handlers = [];

    public void RegisterEventMessage<TEvent>(Action<TEvent> handler) where TEvent : MessageEvent, new()
    {
        ArgumentNullException.ThrowIfNull(handler);

        TEvent prototype = new();
        if (!_handlers.TryGetValue(prototype.EventId, value: out List<Action<IReadOnlyList<object?>>>? handlers))
        {
            handlers = [];
            _handlers.Add(prototype.EventId, handlers);
        }

        handlers.Add(item: rawData =>
        {
            TEvent message = new()
            {
                RawData = rawData
            };
            PacketMapper.MapIndexedData(message);
            handler(message);
        });
    }

    internal void Dispatch(int eventId, IReadOnlyList<object?> rawData)
    {
        if (!_handlers.TryGetValue(eventId, value: out List<Action<IReadOnlyList<object?>>>? handlers))
        {
            return;
        }

        foreach (Action<IReadOnlyList<object?>> handler in handlers)
        {
            handler(rawData);
        }
    }
}