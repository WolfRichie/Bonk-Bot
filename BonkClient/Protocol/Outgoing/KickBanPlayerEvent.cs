using BonkClient.Events;

namespace BonkClient.Protocol.Outgoing;

internal sealed class KickBanPlayerEvent : MessageEvent
{
    public KickBanPlayerEvent() : base(9) {}

    [EventDataIndex(0)] public KickBanPlayerPayload? Payload { get; init; }
}

internal sealed record KickBanPlayerPayload(int Banshortid, bool Kickonly);
