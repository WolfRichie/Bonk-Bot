namespace BonkClient.Events;

public sealed class PlayerLeftEvent() : MessageEvent(5)
{
    [EventDataIndex(0)] public int PlayerId { get; set; }

    [EventDataIndex(1)] public int DepartureFrame { get; set; }
}