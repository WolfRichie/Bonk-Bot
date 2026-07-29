using BonkClient.Events;

namespace BonkClient.Rooms.Events;

internal sealed class RoomCreatedEvent : MessageEvent
{
    public RoomCreatedEvent() : base(2)
    {
    }

    [EventDataIndex(0)]
    public string? RoomAddress { get; set; }

    [EventDataIndex(1)]
    public int Team { get; set; }

    [EventDataIndex(2)]
    public object? MapListQuick { get; set; }
}
