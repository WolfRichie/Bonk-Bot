using BonkClient.Events;

namespace BonkClient.Protocol.Outgoing;

internal sealed class SendBalanceEvent : MessageEvent
{
    public SendBalanceEvent() : base(29) {}

    [EventDataIndex(0)] public SendBalancePayload? Payload { get; init; }
}

internal sealed record SendBalancePayload(int Sid, double Bal);
