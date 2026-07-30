using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Outgoing;

internal class KickBanPlayerEvent() : MessageEvent(9)
{
    [EventDataIndex(0)] public KickBanPlayerPayload? Payload { get; init; }
}

internal record KickBanPlayerPayload(int Banshortid, bool Kickonly);