using BonkClient.Protocol.Events;

namespace BonkClient.Protocol.Outgoing;

internal class CreateRoomEvent() : MessageEvent(12)
{
    [EventDataIndex(0)] public CreateRoomPayload? Payload { get; init; }
}