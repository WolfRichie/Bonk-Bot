using BonkClient.Events;

namespace BonkClient.Protocol.Outgoing;

internal sealed class EchoPingRequestEvent : MessageEvent
{
    public EchoPingRequestEvent() : base(1) {}

    [EventDataIndex(0)] public EchoPingRequestPayload? Payload { get; init; }
}

internal sealed record EchoPingRequestPayload(int Id);