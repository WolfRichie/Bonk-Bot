namespace BonkClient.Events;

public sealed class PlayerPingUpdateEvent : MessageEvent
{
    public PlayerPingUpdateEvent() : base(1) {}

    [EventDataIndex(0)] public Dictionary<string, int> Pings { get; set; } = [];

    [EventDataIndex(1)] public int Id { get; set; }
}