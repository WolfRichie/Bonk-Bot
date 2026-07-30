using BonkClient.Protocol.Events;

namespace BonkClient.Rooms.Events;

internal class RoomCreatedEvent() : MessageEvent(2)
{
    [EventDataIndex(0)] public string? RoomAddress { get; set; }

    [EventDataIndex(1)] public int Team { get; set; }

    [EventDataIndex(2)] public object? MapListQuick { get; set; }
}