using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Incoming;

public class PlayerLeftEvent() : MessageEvent(5)
{
    [EventDataIndex(0)] public int PlayerId { get; set; }

    [EventDataIndex(1)] public int DepartureFrame { get; set; }
}