using BonkClient.Protocol.Events;

namespace BonkClient.Rooms.Events;

internal class RoomShareLinkEvent() : MessageEvent(49)
{
    [EventDataIndex(0)] public int RoomDatabaseId { get; set; }

    [EventDataIndex(1)] public string? BypassCode { get; set; }
}