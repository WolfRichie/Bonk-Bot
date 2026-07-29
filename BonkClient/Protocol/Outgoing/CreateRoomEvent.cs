using BonkClient.Events;

namespace BonkClient.Protocol.Outgoing;

internal sealed class CreateRoomEvent() : MessageEvent(12)
{
    [EventDataIndex(0)] public CreateRoomPayload? Payload { get; init; }
}