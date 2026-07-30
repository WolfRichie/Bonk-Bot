using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Outgoing;

internal class SendBalanceEvent() : MessageEvent(29)
{
    [EventDataIndex(0)] public SendBalancePayload? Payload { get; init; }
}

internal record SendBalancePayload(int Sid, double Bal);