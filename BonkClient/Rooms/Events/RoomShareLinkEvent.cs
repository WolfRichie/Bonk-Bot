using BonkClient.Events;

namespace BonkClient.Rooms.Events;

internal sealed class RoomShareLinkEvent : MessageEvent
{
    public RoomShareLinkEvent() : base(49)
    {
    }

    [EventDataIndex(0)]
    public int RoomDatabaseId { get; set; }

    [EventDataIndex(1)]
    public string? BypassCode { get; set; }
}
