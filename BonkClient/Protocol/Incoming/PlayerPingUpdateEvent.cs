using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Incoming;

public class PlayerPingUpdateEvent() : MessageEvent(1)
{
    [EventDataIndex(0)] public Dictionary<string, int> Pings { get; set; } = [];

    [EventDataIndex(1)] public int Id { get; set; }
}