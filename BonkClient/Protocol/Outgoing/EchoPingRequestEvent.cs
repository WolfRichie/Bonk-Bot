using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Outgoing;

internal class EchoPingRequestEvent() : MessageEvent(1)
{
    [EventDataIndex(0)] public EchoPingRequestPayload? Payload { get; init; }
}

internal record EchoPingRequestPayload(int Id);